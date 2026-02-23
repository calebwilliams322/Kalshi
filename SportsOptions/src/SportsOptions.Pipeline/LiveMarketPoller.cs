using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SportsOptions.Domain.Entities;
using SportsOptions.Domain.Enums;
using SportsOptions.Domain.Interfaces;
using SportsOptions.Infrastructure;
using SportsOptions.KalshiClient;
using SportsOptions.Pipeline.Mapping;
using SportsOptions.Pipeline.Scheduling;

namespace SportsOptions.Pipeline;

public class LiveMarketPoller
{
    private readonly IKalshiApiClient _kalshi;
    private readonly SportsOptionsDbContext _db;
    private readonly IBulkInsertService _bulkInsert;
    private readonly ILogger<LiveMarketPoller> _logger;

    private List<CollectionConfig>? _configCache;
    private DateTimeOffset _configCacheExpiry = DateTimeOffset.MinValue;

    public LiveMarketPoller(
        IKalshiApiClient kalshi,
        SportsOptionsDbContext db,
        IBulkInsertService bulkInsert,
        ILogger<LiveMarketPoller> logger)
    {
        _kalshi = kalshi;
        _db = db;
        _bulkInsert = bulkInsert;
        _logger = logger;
    }

    public async Task PollDueMarketsAsync(int maxPolls, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var configs = await GetCollectionConfigsAsync(ct);

        // Poll markets already in DB that are open, ordered by stalest first
        var openMarkets = await _db.Markets
            .Where(m => m.Status == MarketStatus.Open)
            .OrderBy(m => m.LastPolledAt ?? DateTimeOffset.MinValue)
            .Take(maxPolls * 3) // fetch extra to filter by regime interval
            .ToListAsync(ct);

        var snapshots = new List<MarketSnapshot>();
        var polled = 0;

        foreach (var market in openMarkets)
        {
            if (polled >= maxPolls) break;
            ct.ThrowIfCancellationRequested();

            var regime = DataRegimeResolver.Resolve(market, now);
            var config = configs.FirstOrDefault(c => c.DataRegime == regime);
            var pollIntervalSec = config?.PollIntervalSec ?? 300;

            // Check if market is due for polling
            if (market.LastPolledAt.HasValue &&
                (now - market.LastPolledAt.Value).TotalSeconds < pollIntervalSec)
            {
                continue;
            }

            try
            {
                var dto = await _kalshi.GetMarketAsync(market.KalshiTicker!, ct);
                if (dto is null) continue;

                var timeToExpiry = DataRegimeResolver.ComputeTimeToExpirySec(market, now);
                var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, market.Id, regime, timeToExpiry);
                snapshots.Add(snapshot);

                // Update market prices and status from API response
                market.YesAsk = KalshiToEntityMapper.CentsToProbability(dto.YesAsk);
                market.YesBid = KalshiToEntityMapper.CentsToProbability(dto.YesBid);
                market.NoAsk = KalshiToEntityMapper.CentsToProbability(dto.NoAsk);
                market.NoBid = KalshiToEntityMapper.CentsToProbability(dto.NoBid);
                market.LastPrice = KalshiToEntityMapper.CentsToProbability(dto.LastPrice);
                market.Volume = dto.Volume ?? market.Volume;
                market.OpenInterest = dto.OpenInterest ?? market.OpenInterest;
                market.LastPolledAt = now;
                market.UpdatedAt = now;

                polled++;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to poll market {Ticker}, skipping", market.KalshiTicker);
            }
        }

        if (snapshots.Count > 0)
        {
            try
            {
                await _bulkInsert.BulkInsertSnapshotsAsync(snapshots, ct);
                await _db.SaveChangesAsync(ct);
                _logger.LogDebug("Live poll: inserted {Count} snapshots", snapshots.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to insert live poll snapshots");
            }
        }
    }

    private async Task<List<CollectionConfig>> GetCollectionConfigsAsync(CancellationToken ct)
    {
        if (_configCache is not null && DateTimeOffset.UtcNow < _configCacheExpiry)
            return _configCache;

        _configCache = await _db.CollectionConfigs.Where(c => c.Active).ToListAsync(ct);
        _configCacheExpiry = DateTimeOffset.UtcNow.AddMinutes(10);
        return _configCache;
    }
}
