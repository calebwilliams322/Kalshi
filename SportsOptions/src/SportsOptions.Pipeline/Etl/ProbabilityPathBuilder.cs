using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SportsOptions.Domain.Entities;
using SportsOptions.Domain.Enums;
using SportsOptions.Domain.Interfaces;
using SportsOptions.Infrastructure;

namespace SportsOptions.Pipeline.Etl;

public class ProbabilityPathBuilder
{
    private readonly SportsOptionsDbContext _db;
    private readonly IBulkInsertService _bulkInsert;
    private readonly EtlOptions _options;
    private readonly ILogger<ProbabilityPathBuilder> _logger;

    public ProbabilityPathBuilder(
        SportsOptionsDbContext db,
        IBulkInsertService bulkInsert,
        IOptions<EtlOptions> options,
        ILogger<ProbabilityPathBuilder> logger)
    {
        _db = db;
        _bulkInsert = bulkInsert;
        _options = options.Value;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        _logger.LogInformation("Starting probability paths ETL");

        // Find eligible markets
        var query = _db.Markets
            .Where(m => m.Status == MarketStatus.Settled
                        && m.CandlesticksBackfilled
                        && !m.ProbabilityPathsBuilt);

        if (_options.MaxMarketsPerRun > 0)
            query = query.Take(_options.MaxMarketsPerRun);

        var markets = await query.ToListAsync(ct);
        _logger.LogInformation("Found {Count} eligible markets for ETL", markets.Count);

        var processed = 0;

        foreach (var market in markets)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                // Check candlestick count
                var candlestickCount = await _db.Candlesticks
                    .CountAsync(c => c.MarketId == market.Id, ct);

                if (candlestickCount < _options.MinSnapshotsRequired)
                {
                    _logger.LogDebug("Market {Ticker} has only {Count} candlesticks (min={Min}), skipping",
                        market.KalshiTicker, candlestickCount, _options.MinSnapshotsRequired);
                    // Mark as built to avoid re-checking
                    market.ProbabilityPathsBuilt = true;
                    market.UpdatedAt = DateTimeOffset.UtcNow;
                    continue;
                }

                foreach (var interval in _options.ResampleIntervals)
                {
                    var paths = await BuildPathsForMarket(market, interval, ct);
                    if (paths.Count == 0) continue;

                    for (var i = 0; i < paths.Count; i += _options.BulkInsertBatchSize)
                    {
                        var batch = paths.Skip(i).Take(_options.BulkInsertBatchSize).ToList();
                        await _bulkInsert.BulkInsertProbabilityPathsAsync(batch, ct);
                    }

                    _logger.LogDebug("Built {Count} path points for market {Ticker} at {Interval}",
                        paths.Count, market.KalshiTicker, interval);
                }

                market.ProbabilityPathsBuilt = true;
                market.UpdatedAt = DateTimeOffset.UtcNow;
                processed++;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ETL failed for market {Ticker}", market.KalshiTicker);
            }
        }

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("ETL complete. Processed {Count} markets", processed);
    }

    private async Task<List<ProbabilityPath>> BuildPathsForMarket(Market market, string interval, CancellationToken ct)
    {
        var candlesticks = await _db.Candlesticks
            .Where(c => c.MarketId == market.Id)
            .OrderBy(c => c.PeriodEnd)
            .Select(c => new { c.PeriodEnd, c.PriceClose, c.YesAskClose, c.YesBidClose, c.DataRegime })
            .ToListAsync(ct);

        if (candlesticks.Count == 0) return [];

        var intervalSpan = ParseInterval(interval);
        var openTime = market.OpenTime ?? candlesticks[0].PeriodEnd;
        var closeTime = market.CloseTime ?? candlesticks[^1].PeriodEnd;
        var expirationTime = market.ExpirationTime ?? closeTime;
        var totalLifetime = (expirationTime - openTime).TotalHours;

        // Build time grid
        var gridPoints = new List<DateTimeOffset>();
        var t = openTime;
        while (t <= closeTime)
        {
            gridPoints.Add(t);
            t += intervalSpan;
        }

        if (gridPoints.Count == 0) return [];

        // Forward-fill: for each grid point, find most recent candlestick
        var paths = new List<ProbabilityPath>();
        var candleIdx = 0;
        decimal? prevP = null;
        decimal? prevLogit = null;
        var dpWindow20 = new Queue<decimal>();
        var dpWindow50 = new Queue<decimal>();

        foreach (var gridT in gridPoints)
        {
            // Advance candlestick index to find most recent candlestick <= gridT
            while (candleIdx < candlesticks.Count - 1 && candlesticks[candleIdx + 1].PeriodEnd <= gridT)
                candleIdx++;

            // Only emit if we have a candlestick at or before this grid point
            if (candlesticks[candleIdx].PeriodEnd > gridT)
                continue;

            var candle = candlesticks[candleIdx];

            // Use PriceClose as primary probability; fall back to mid of YesAsk/YesBid close
            var rawP = candle.PriceClose
                ?? ((candle.YesAskClose.HasValue && candle.YesBidClose.HasValue)
                    ? (candle.YesAskClose.Value + candle.YesBidClose.Value) / 2m
                    : 0.5m);

            // Clamp p to [0.01, 0.99]
            var p = Math.Clamp(rawP, 0.01m, 0.99m);
            var pDouble = (double)p;
            var logitP = (decimal)Math.Log(pDouble / (1.0 - pDouble));

            var tau = (decimal)(expirationTime - gridT).TotalHours;
            var tauFraction = totalLifetime > 0 ? (decimal)((gridT - openTime).TotalHours / totalLifetime) : 0m;

            decimal? dp = prevP.HasValue ? p - prevP.Value : null;
            decimal? dpSquared = dp.HasValue ? dp.Value * dp.Value : null;
            decimal? dLogit = prevLogit.HasValue ? logitP - prevLogit.Value : null;

            // Rolling realized vol
            if (dp.HasValue)
            {
                dpWindow20.Enqueue(dp.Value);
                dpWindow50.Enqueue(dp.Value);
                if (dpWindow20.Count > 20) dpWindow20.Dequeue();
                if (dpWindow50.Count > 50) dpWindow50.Dequeue();
            }

            var realizedVol20 = dpWindow20.Count >= 2 ? ComputeStdDev(dpWindow20) : (decimal?)null;
            var realizedVol50 = dpWindow50.Count >= 2 ? ComputeStdDev(dpWindow50) : (decimal?)null;

            paths.Add(new ProbabilityPath
            {
                MarketId = market.Id,
                T = gridT,
                Tau = tau,
                TauFraction = tauFraction,
                P = p,
                LogitP = logitP,
                LogOdds = logitP,
                Dp = dp,
                DpSquared = dpSquared,
                DLogit = dLogit,
                RealizedVol20 = realizedVol20,
                RealizedVol50 = realizedVol50,
                DataRegime = candle.DataRegime,
                ResampleInterval = interval,
            });

            prevP = p;
            prevLogit = logitP;
        }

        return paths;
    }

    private static TimeSpan ParseInterval(string interval)
    {
        return interval.ToLowerInvariant() switch
        {
            "1min" => TimeSpan.FromMinutes(1),
            "5min" => TimeSpan.FromMinutes(5),
            "15min" => TimeSpan.FromMinutes(15),
            "30min" => TimeSpan.FromMinutes(30),
            "1h" or "60min" => TimeSpan.FromHours(1),
            _ => TimeSpan.FromMinutes(5),
        };
    }

    private static decimal ComputeStdDev(IEnumerable<decimal> values)
    {
        var list = values.ToList();
        if (list.Count < 2) return 0m;

        var mean = list.Average();
        var sumSqDiff = list.Sum(v => (v - mean) * (v - mean));
        var variance = sumSqDiff / (list.Count - 1);
        return (decimal)Math.Sqrt((double)variance);
    }
}
