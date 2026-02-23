using SportsOptions.Domain.Entities;
using SportsOptions.Domain.Enums;
using SportsOptions.KalshiClient.Dtos;

namespace SportsOptions.Pipeline.Mapping;

public static class KalshiToEntityMapper
{
    /// <summary>
    /// Convert Kalshi cents (1-99) to decimal probability (0.0100-0.9900).
    /// </summary>
    public static decimal? CentsToProbability(int? cents)
    {
        if (cents is null or 0) return null;
        return cents.Value / 100m;
    }

    public static Event MapEvent(KalshiEventDto dto, int sportId, DataRegime regime, MarketStatus status = MarketStatus.Settled)
    {
        return new Event
        {
            SportId = sportId,
            KalshiEventTicker = dto.EventTicker,
            KalshiSeries = dto.SeriesTicker,
            Title = dto.Title,
            EventType = InferEventType(regime),
            DataRegime = regime,
            Status = status,
            Metadata = "{}",
        };
    }

    public static Market MapMarket(KalshiMarketDto dto, int eventId)
    {
        var status = MapStatus(dto.Status);
        return new Market
        {
            EventId = eventId,
            KalshiTicker = dto.Ticker,
            KalshiMarketId = dto.MarketId,
            MarketType = InferMarketType(dto),
            Title = dto.Title,
            Subtitle = dto.Subtitle,
            Threshold = InferThreshold(dto),
            YesAsk = CentsToProbability(dto.YesAsk),
            YesBid = CentsToProbability(dto.YesBid),
            NoAsk = CentsToProbability(dto.NoAsk),
            NoBid = CentsToProbability(dto.NoBid),
            LastPrice = CentsToProbability(dto.LastPrice),
            Volume = dto.Volume ?? 0,
            OpenInterest = dto.OpenInterest ?? 0,
            Status = status,
            SettlementValue = MapSettlement(dto.Result),
            SettledAt = ParseTimestamp(dto.CloseTime),
            OpenTime = ParseTimestamp(dto.OpenTime),
            CloseTime = ParseTimestamp(dto.CloseTime),
            ExpirationTime = ParseTimestamp(dto.ExpirationTime ?? dto.LatestExpirationTime),
            Metadata = "{}",
        };
    }

    public static MarketSnapshot CandlestickToSnapshot(KalshiCandlestickDto candle, int marketId, DataRegime? regime = null)
    {
        var yesAsk = CentsToProbability(candle.YesAsk?.Close);
        var yesBid = CentsToProbability(candle.YesBid?.Close);
        var close = CentsToProbability(candle.Price?.Close);
        var mid = (yesAsk.HasValue && yesBid.HasValue)
            ? (yesAsk.Value + yesBid.Value) / 2m
            : close;

        return new MarketSnapshot
        {
            MarketId = marketId,
            CapturedAt = DateTimeOffset.FromUnixTimeSeconds(candle.EndPeriodTs),
            YesAsk = yesAsk,
            YesBid = yesBid,
            NoAsk = null, // Kalshi candlesticks don't include no_ask/no_bid
            NoBid = null,
            MidPrice = mid,
            Spread = (yesAsk.HasValue && yesBid.HasValue) ? yesAsk.Value - yesBid.Value : null,
            Volume = candle.Volume,
            OpenInterest = candle.OpenInterest,
            DataRegime = regime,
            LogitMid = ComputeLogit(mid),
            Metadata = "{}",
        };
    }

    public static Candlestick MapCandlestick(KalshiCandlestickDto dto, int marketId, int intervalMinutes, DataRegime? regime)
    {
        return new Candlestick
        {
            MarketId = marketId,
            PeriodEnd = DateTimeOffset.FromUnixTimeSeconds(dto.EndPeriodTs),
            IntervalMinutes = intervalMinutes,

            PriceOpen = CentsToProbability(dto.Price?.Open),
            PriceHigh = CentsToProbability(dto.Price?.High),
            PriceLow = CentsToProbability(dto.Price?.Low),
            PriceClose = CentsToProbability(dto.Price?.Close),

            YesAskOpen = CentsToProbability(dto.YesAsk?.Open),
            YesAskHigh = CentsToProbability(dto.YesAsk?.High),
            YesAskLow = CentsToProbability(dto.YesAsk?.Low),
            YesAskClose = CentsToProbability(dto.YesAsk?.Close),

            YesBidOpen = CentsToProbability(dto.YesBid?.Open),
            YesBidHigh = CentsToProbability(dto.YesBid?.High),
            YesBidLow = CentsToProbability(dto.YesBid?.Low),
            YesBidClose = CentsToProbability(dto.YesBid?.Close),

            Volume = dto.Volume,
            OpenInterest = dto.OpenInterest,
            DataRegime = regime,
        };
    }

    public static Trade MapTrade(KalshiTradeDto dto, int marketId)
    {
        return new Trade
        {
            MarketId = marketId,
            KalshiTradeId = dto.TradeId,
            TradedAt = ParseTimestamp(dto.CreatedTime) ?? DateTimeOffset.UtcNow,
            Price = CentsToProbability(dto.YesPrice) ?? 0m,
            Count = dto.Count ?? 1,
            Side = "yes",
            TakerSide = dto.TakerSide,
            Metadata = "{}",
        };
    }

    public static MarketSnapshot LiveSnapshotFromMarketDto(KalshiMarketDto dto, int marketId, DataRegime regime, int? timeToExpirySec)
    {
        var yesAsk = CentsToProbability(dto.YesAsk);
        var yesBid = CentsToProbability(dto.YesBid);
        var noAsk = CentsToProbability(dto.NoAsk);
        var noBid = CentsToProbability(dto.NoBid);
        var mid = (yesAsk.HasValue && yesBid.HasValue)
            ? (yesAsk.Value + yesBid.Value) / 2m
            : CentsToProbability(dto.LastPrice);

        return new MarketSnapshot
        {
            MarketId = marketId,
            CapturedAt = DateTimeOffset.UtcNow,
            YesAsk = yesAsk,
            YesBid = yesBid,
            NoAsk = noAsk,
            NoBid = noBid,
            MidPrice = mid,
            Spread = (yesAsk.HasValue && yesBid.HasValue) ? yesAsk.Value - yesBid.Value : null,
            Volume = dto.Volume,
            OpenInterest = dto.OpenInterest,
            DataRegime = regime,
            LogitMid = ComputeLogit(mid),
            TimeToExpirySec = timeToExpirySec,
            Metadata = "{}",
        };
    }

    private static decimal? ComputeLogit(decimal? p)
    {
        if (p is null or 0m or 1m) return null;
        var val = (double)p.Value;
        return (decimal)Math.Log(val / (1.0 - val));
    }

    private static MarketStatus MapStatus(string? status)
    {
        return status?.ToLowerInvariant() switch
        {
            "active" or "open" => MarketStatus.Open,
            "closed" => MarketStatus.Closed,
            "determined" or "finalized" or "settled" => MarketStatus.Settled,
            "initialized" or "inactive" => MarketStatus.NotYetOpen,
            _ => MarketStatus.NotYetOpen
        };
    }

    private static short? MapSettlement(string? result)
    {
        return result?.ToLowerInvariant() switch
        {
            "yes" => 1,
            "no" => 0,
            _ => null
        };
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

    private static MarketType InferMarketType(KalshiMarketDto dto)
    {
        var title = dto.Title?.ToLowerInvariant() ?? "";
        var ticker = dto.Ticker?.ToUpperInvariant() ?? "";

        if (ticker.Contains("SPREAD") || title.Contains("spread") || title.Contains("cover"))
            return MarketType.Spread;
        if (ticker.Contains("PTS") || title.Contains("over") || title.Contains("under") || title.Contains("total"))
            return MarketType.Total;
        if (title.Contains("points") || title.Contains("rebounds") || title.Contains("assists") ||
            title.Contains("yards") || title.Contains("touchdowns") || title.Contains("strikeouts"))
            return MarketType.PlayerProp;
        if (ticker.Contains("CHAMP") || title.Contains("championship") || title.Contains("win the"))
            return MarketType.FuturesChampion;
        if (title.Contains("conference"))
            return MarketType.FuturesConference;
        if (title.Contains("division"))
            return MarketType.FuturesDivision;
        if (title.Contains("mvp") || title.Contains("rookie"))
            return MarketType.FuturesAward;
        if (title.Contains("win"))
            return MarketType.Moneyline;

        return MarketType.Other;
    }

    private static decimal? InferThreshold(KalshiMarketDto dto)
    {
        if (dto.FloorStrike.HasValue)
            return (decimal)dto.FloorStrike.Value;
        if (dto.CapStrike.HasValue)
            return (decimal)dto.CapStrike.Value;
        return null;
    }

    private static DateTimeOffset? ParseTimestamp(string? ts)
    {
        if (string.IsNullOrWhiteSpace(ts)) return null;
        if (DateTimeOffset.TryParse(ts, out var result)) return result;
        if (long.TryParse(ts, out var unix)) return DateTimeOffset.FromUnixTimeSeconds(unix);
        return null;
    }
}
