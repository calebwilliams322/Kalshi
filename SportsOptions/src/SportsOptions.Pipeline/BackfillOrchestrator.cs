using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SportsOptions.Domain.Entities;
using SportsOptions.Domain.Enums;
using SportsOptions.Domain.Interfaces;
using SportsOptions.Infrastructure;
using SportsOptions.KalshiClient;
using SportsOptions.KalshiClient.Dtos;
using SportsOptions.Pipeline.Mapping;

namespace SportsOptions.Pipeline;

public class BackfillOrchestrator
{
    private readonly IKalshiApiClient _kalshi;
    private readonly SportsOptionsDbContext _db;
    private readonly IBulkInsertService _bulkInsert;
    private readonly BackfillOptions _options;
    private readonly ILogger<BackfillOrchestrator> _logger;

    public BackfillOrchestrator(
        IKalshiApiClient kalshi,
        SportsOptionsDbContext db,
        IBulkInsertService bulkInsert,
        IOptions<BackfillOptions> options,
        ILogger<BackfillOrchestrator> logger)
    {
        _kalshi = kalshi;
        _db = db;
        _bulkInsert = bulkInsert;
        _options = options.Value;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        _logger.LogInformation("Starting deep historical backfill");

        await SeedSportsAsync(ct);

        // Discover all NBA series to get series tickers
        var series = await DiscoverSeriesAsync(ct);
        _logger.LogInformation("Discovered {Count} sports series for backfill", series.Count);

        var totalMarketsProcessed = 0;

        foreach (var s in series)
        {
            if (_options.MaxMarketsPerRun >= 0 && totalMarketsProcessed >= _options.MaxMarketsPerRun)
            {
                _logger.LogInformation("Reached max markets per run ({Max}), stopping", _options.MaxMarketsPerRun);
                break;
            }

            ct.ThrowIfCancellationRequested();

            _logger.LogInformation("Deep backfill for series: {Ticker} — {Title}", s.Ticker, s.Title);

            try
            {
                totalMarketsProcessed += await BackfillSeriesAsync(s, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error backfilling series {Ticker}", s.Ticker);
            }
        }

        _logger.LogInformation("Backfill complete. Processed {Count} markets total", totalMarketsProcessed);
    }

    /// <summary>
    /// Fetches ALL settled markets for a series directly via GET /markets with
    /// series_ticker + status=settled. The API returns them paginated via cursor.
    /// No time-windowing needed — cursor pagination handles everything.
    /// </summary>
    private async Task<int> BackfillSeriesAsync(KalshiSeriesDto series, CancellationToken ct)
    {
        var sportCode = InferSportFromSeries(series.Ticker);
        var sport = await _db.Sports.FirstOrDefaultAsync(s => s.Code == sportCode, ct);
        if (sport is null)
        {
            _logger.LogWarning("No sport found for series {Ticker}, skipping", series.Ticker);
            return 0;
        }

        var regime = InferDataRegime(series.Ticker);
        var marketsProcessed = 0;

        // Fetch all settled markets for this series directly via /markets endpoint
        var markets = new List<KalshiMarketDto>();
        try
        {
            await foreach (var m in _kalshi.GetMarketsAsync(
                seriesTicker: series.Ticker, status: "settled", ct: ct))
            {
                markets.Add(m);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching settled markets for series {Ticker}", series.Ticker);
            return 0;
        }

        _logger.LogInformation("Found {Count} settled markets for series {Ticker}", markets.Count, series.Ticker);

        // Group by event ticker for efficient event upserts
        var byEvent = markets
            .Where(m => m.EventTicker is not null)
            .GroupBy(m => m.EventTicker!);

        foreach (var eventGroup in byEvent)
        {
            if (_options.MaxMarketsPerRun >= 0 && marketsProcessed >= _options.MaxMarketsPerRun)
                break;

            ct.ThrowIfCancellationRequested();

            try
            {
                // Upsert event (create a minimal event from the market data)
                var dbEvent = await _db.Events.FirstOrDefaultAsync(
                    e => e.KalshiEventTicker == eventGroup.Key, ct);

                if (dbEvent is null)
                {
                    dbEvent = new Event
                    {
                        SportId = sport.Id,
                        KalshiEventTicker = eventGroup.Key,
                        KalshiSeries = series.Ticker,
                        Title = eventGroup.Key, // Will be updated if we later fetch from events API
                        EventType = InferEventType(regime),
                        DataRegime = regime,
                        Status = MarketStatus.Settled,
                        Metadata = "{}",
                    };
                    _db.Events.Add(dbEvent);
                    await _db.SaveChangesAsync(ct);
                    _logger.LogDebug("Created event: {Ticker}", eventGroup.Key);
                }

                foreach (var mktDto in eventGroup)
                {
                    if (_options.MaxMarketsPerRun >= 0 && marketsProcessed >= _options.MaxMarketsPerRun)
                        break;

                    ct.ThrowIfCancellationRequested();

                    try
                    {
                        var dbMarket = await _db.Markets.FirstOrDefaultAsync(
                            m => m.KalshiTicker == mktDto.Ticker, ct);

                        if (dbMarket is null)
                        {
                            dbMarket = KalshiToEntityMapper.MapMarket(mktDto, dbEvent.Id);
                            _db.Markets.Add(dbMarket);
                            await _db.SaveChangesAsync(ct);
                        }

                        // Fetch candlesticks
                        await FetchAndInsertCandlesticksAsync(dbMarket, series.Ticker, regime, ct);

                        if (_options.FetchTrades)
                        {
                            await FetchAndInsertTradesAsync(dbMarket, ct);
                        }

                        marketsProcessed++;

                        if (marketsProcessed % 50 == 0)
                        {
                            _logger.LogInformation(
                                "Progress: {Processed} markets processed for series {Ticker}",
                                marketsProcessed, series.Ticker);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing market {Ticker}", mktDto.Ticker);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing event group {EventTicker}", eventGroup.Key);
            }
        }

        _logger.LogInformation("Backfilled {Count} markets for series {Ticker}", marketsProcessed, series.Ticker);
        return marketsProcessed;
    }

    private async Task FetchAndInsertCandlesticksAsync(Market dbMarket, string seriesTicker, DataRegime regime, CancellationToken ct)
    {
        if (dbMarket.CandlesticksBackfilled)
        {
            _logger.LogDebug("Skipping already-backfilled market {Ticker}", dbMarket.KalshiTicker);
            return;
        }

        // Compute start_ts: use market open_time or 7 days before close
        var startTs = dbMarket.OpenTime?.ToUnixTimeSeconds()
            ?? (dbMarket.CloseTime?.AddDays(-7).ToUnixTimeSeconds())
            ?? (DateTimeOffset.UtcNow.AddDays(-30).ToUnixTimeSeconds());
        var endTs = dbMarket.CloseTime?.ToUnixTimeSeconds()
            ?? dbMarket.ExpirationTime?.ToUnixTimeSeconds()
            ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        IReadOnlyList<KalshiCandlestickDto> candles;
        try
        {
            candles = await _kalshi.GetCandlesticksAsync(
                seriesTicker, dbMarket.KalshiTicker!,
                startTs: startTs, endTs: endTs,
                periodInterval: _options.CandlestickIntervalMinutes,
                ct: ct);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogDebug("Candlesticks not available for {Ticker}: {Status}", dbMarket.KalshiTicker, ex.StatusCode);
            return;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch candlesticks for {Ticker}, skipping", dbMarket.KalshiTicker);
            return;
        }

        if (candles.Count == 0) return;

        var candlesticks = candles
            .Select(c =>
            {
                var candle = KalshiToEntityMapper.MapCandlestick(c, dbMarket.Id, _options.CandlestickIntervalMinutes, regime);
                if (dbMarket.ExpirationTime.HasValue)
                {
                    var diff = dbMarket.ExpirationTime.Value - candle.PeriodEnd;
                    candle.TimeToExpirySec = Math.Max(0, (int)diff.TotalSeconds);
                }
                return candle;
            })
            .ToList();

        // Bulk insert in batches
        for (var i = 0; i < candlesticks.Count; i += _options.BulkInsertBatchSize)
        {
            var batch = candlesticks.Skip(i).Take(_options.BulkInsertBatchSize).ToList();
            await _bulkInsert.BulkInsertCandlesticksAsync(batch, ct);
        }

        dbMarket.CandlesticksBackfilled = true;
        dbMarket.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(ct);

        _logger.LogDebug("Inserted {Count} candlesticks for market {Ticker}", candlesticks.Count, dbMarket.KalshiTicker);
    }

    private async Task FetchAndInsertTradesAsync(Market dbMarket, CancellationToken ct)
    {
        var trades = new List<Trade>();
        await foreach (var tradeDto in _kalshi.GetTradesAsync(ticker: dbMarket.KalshiTicker, ct: ct))
        {
            trades.Add(KalshiToEntityMapper.MapTrade(tradeDto, dbMarket.Id));

            if (trades.Count >= _options.BulkInsertBatchSize)
            {
                await _bulkInsert.BulkInsertTradesAsync(trades, ct);
                trades.Clear();
            }
        }

        if (trades.Count > 0)
        {
            await _bulkInsert.BulkInsertTradesAsync(trades, ct);
        }
    }

    private async Task SeedSportsAsync(CancellationToken ct)
    {
        if (await _db.Sports.AnyAsync(ct)) return;

        _logger.LogInformation("Seeding reference sports data");

        var sports = new[]
        {
            new Sport { Code = SportType.Nba, Name = "National Basketball Association", ShortName = "NBA", CurrentSeason = "2025-26" },
            new Sport { Code = SportType.Nfl, Name = "National Football League", ShortName = "NFL", CurrentSeason = "2025-26" },
            new Sport { Code = SportType.Mlb, Name = "Major League Baseball", ShortName = "MLB", CurrentSeason = "2025" },
            new Sport { Code = SportType.Nhl, Name = "National Hockey League", ShortName = "NHL", CurrentSeason = "2025-26" },
            new Sport { Code = SportType.Soccer, Name = "Soccer", ShortName = "Soccer" },
            new Sport { Code = SportType.Other, Name = "Other", ShortName = "Other" },
        };

        _db.Sports.AddRange(sports);
        await _db.SaveChangesAsync(ct);

        if (!await _db.CollectionConfigs.AnyAsync(ct))
        {
            _logger.LogInformation("Seeding collection configs");
            _db.CollectionConfigs.AddRange(
                new CollectionConfig { DataRegime = DataRegime.PreGame, PollIntervalSec = 300, Description = "Every 5 min, starting 48h before game", StartOffsetSec = 172800, StopOffsetSec = 0 },
                new CollectionConfig { DataRegime = DataRegime.Live, PollIntervalSec = 30, Description = "Every 30 sec during game", StartOffsetSec = 0, StopOffsetSec = 7200 },
                new CollectionConfig { DataRegime = DataRegime.Futures, PollIntervalSec = 1800, Description = "Every 30 min for long-term markets" },
                new CollectionConfig { DataRegime = DataRegime.PlayerProp, PollIntervalSec = 300, Description = "Every 5 min pre-game, 30 sec live", StartOffsetSec = 172800, StopOffsetSec = 7200 }
            );
            await _db.SaveChangesAsync(ct);
        }
    }

    private async Task<List<KalshiSeriesDto>> DiscoverSeriesAsync(CancellationToken ct)
    {
        var all = new List<KalshiSeriesDto>();
        await foreach (var s in _kalshi.GetSeriesAsync(category: "Sports", ct: ct))
        {
            if (_options.SeriesFilter.Count > 0 &&
                !_options.SeriesFilter.Any(f => s.Ticker.Contains(f, StringComparison.OrdinalIgnoreCase)))
                continue;

            all.Add(s);
        }
        return all;
    }

    private static SportType InferSportFromSeries(string seriesTicker)
    {
        var upper = seriesTicker.ToUpperInvariant();
        if (upper.Contains("NBA")) return SportType.Nba;
        if (upper.Contains("NFL")) return SportType.Nfl;
        if (upper.Contains("MLB")) return SportType.Mlb;
        if (upper.Contains("NHL")) return SportType.Nhl;
        if (upper.Contains("SOCCER") || upper.Contains("MLS") || upper.Contains("EPL")) return SportType.Soccer;
        return SportType.Other;
    }

    private static DataRegime InferDataRegime(string seriesTicker)
    {
        var upper = seriesTicker.ToUpperInvariant();
        if (upper.Contains("PTS") || upper.Contains("PROP") || upper.Contains("REB") || upper.Contains("AST"))
            return DataRegime.PlayerProp;
        if (upper.Contains("CHAMP") || upper.Contains("CONF") || upper.Contains("DIV") || upper.Contains("MVP"))
            return DataRegime.Futures;
        return DataRegime.PreGame;
    }

    private static string InferEventType(DataRegime regime)
    {
        return regime switch
        {
            DataRegime.Futures => "futures",
            DataRegime.PlayerProp => "single_game",
            _ => "single_game"
        };
    }
}
