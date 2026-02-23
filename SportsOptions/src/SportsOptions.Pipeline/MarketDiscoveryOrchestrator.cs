using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SportsOptions.Domain.Entities;
using SportsOptions.Domain.Enums;
using SportsOptions.Infrastructure;
using SportsOptions.KalshiClient;
using SportsOptions.KalshiClient.Dtos;
using SportsOptions.Pipeline.Mapping;

namespace SportsOptions.Pipeline;

public class MarketDiscoveryOrchestrator
{
    private readonly IKalshiApiClient _kalshi;
    private readonly SportsOptionsDbContext _db;
    private readonly DiscoveryOptions _options;
    private readonly ILogger<MarketDiscoveryOrchestrator> _logger;

    public MarketDiscoveryOrchestrator(
        IKalshiApiClient kalshi,
        SportsOptionsDbContext db,
        IOptions<DiscoveryOptions> options,
        ILogger<MarketDiscoveryOrchestrator> logger)
    {
        _kalshi = kalshi;
        _db = db;
        _options = options.Value;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken ct)
    {
        _logger.LogInformation("Starting market discovery");

        await SeedSportsAsync(ct);

        var series = await DiscoverSeriesAsync(ct);
        _logger.LogInformation("Discovered {Count} sports series", series.Count);

        var marketsDiscovered = 0;

        foreach (var s in series)
        {
            ct.ThrowIfCancellationRequested();

            _logger.LogInformation("Discovering open events for series: {Ticker} — {Title}", s.Ticker, s.Title);

            var events = new List<KalshiEventDto>();
            try
            {
                await foreach (var evt in _kalshi.GetEventsAsync(seriesTicker: s.Ticker, status: "open", ct: ct))
                {
                    events.Add(evt);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching open events for series {Ticker}, skipping", s.Ticker);
                continue;
            }

            _logger.LogInformation("Found {Count} open events for series {Ticker}", events.Count, s.Ticker);

            foreach (var evt in events)
            {
                ct.ThrowIfCancellationRequested();

                try
                {
                    marketsDiscovered += await ProcessEventAsync(evt, s, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing event {EventTicker}", evt.EventTicker);
                }
            }
        }

        _logger.LogInformation("Discovery complete. Discovered {Count} markets", marketsDiscovered);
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

    private async Task<int> ProcessEventAsync(KalshiEventDto evt, KalshiSeriesDto series, CancellationToken ct)
    {
        var sportCode = InferSportFromSeries(series.Ticker);
        var sport = await _db.Sports.FirstOrDefaultAsync(s => s.Code == sportCode, ct);
        if (sport is null)
        {
            _logger.LogWarning("No sport found for series {Ticker}, skipping", series.Ticker);
            return 0;
        }

        var regime = InferDataRegime(series.Ticker);

        // Upsert event
        var dbEvent = await _db.Events.FirstOrDefaultAsync(e => e.KalshiEventTicker == evt.EventTicker, ct);
        if (dbEvent is null)
        {
            dbEvent = KalshiToEntityMapper.MapEvent(evt, sport.Id, regime, MarketStatus.Open);
            _db.Events.Add(dbEvent);
            await _db.SaveChangesAsync(ct);
            _logger.LogDebug("Created event: {Ticker}", evt.EventTicker);
        }

        // Get markets for this event
        var markets = new List<KalshiMarketDto>();
        if (evt.Markets is { Count: > 0 })
        {
            markets.AddRange(evt.Markets);
        }
        else
        {
            await foreach (var m in _kalshi.GetMarketsAsync(eventTicker: evt.EventTicker, ct: ct))
                markets.Add(m);
        }

        var marketsProcessed = 0;

        foreach (var mktDto in markets)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                var dbMarket = await _db.Markets.FirstOrDefaultAsync(m => m.KalshiTicker == mktDto.Ticker, ct);
                if (dbMarket is null)
                {
                    dbMarket = KalshiToEntityMapper.MapMarket(mktDto, dbEvent.Id);
                    _db.Markets.Add(dbMarket);
                    await _db.SaveChangesAsync(ct);
                }

                marketsProcessed++;
                _logger.LogDebug("Discovered market {Ticker}", mktDto.Ticker);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error discovering market {Ticker}", mktDto.Ticker);
            }
        }

        return marketsProcessed;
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
}
