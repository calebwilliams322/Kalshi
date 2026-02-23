using System.Text.Json;
using System.Text.Json.Serialization;

namespace SportsOptions.KalshiClient.Dtos;

// ─── Pagination wrapper ───
public record KalshiPagedResponse<T>
{
    [JsonPropertyName("cursor")]
    public string? Cursor { get; init; }

    // Different endpoints use different collection names, so we deserialize manually
}

// ─── Series ───
public record KalshiSeriesResponse
{
    [JsonPropertyName("series")]
    public List<KalshiSeriesDto> Series { get; init; } = [];

    [JsonPropertyName("cursor")]
    public string? Cursor { get; init; }
}

public record KalshiSeriesDto
{
    [JsonPropertyName("ticker")]
    public string Ticker { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("category")]
    public string? Category { get; init; }

    [JsonPropertyName("frequency")]
    public string? Frequency { get; init; }

    [JsonPropertyName("tags")]
    public List<string>? Tags { get; init; }
}

// ─── Events ───
public record KalshiEventsResponse
{
    [JsonPropertyName("events")]
    public List<KalshiEventDto> Events { get; init; } = [];

    [JsonPropertyName("cursor")]
    public string? Cursor { get; init; }
}

public record KalshiEventDto
{
    [JsonPropertyName("event_ticker")]
    public string EventTicker { get; init; } = string.Empty;

    [JsonPropertyName("series_ticker")]
    public string? SeriesTicker { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("category")]
    public string? Category { get; init; }

    [JsonPropertyName("sub_title")]
    public string? SubTitle { get; init; }

    [JsonPropertyName("mutually_exclusive")]
    public bool MutuallyExclusive { get; init; }

    [JsonPropertyName("strike_date")]
    public string? StrikeDate { get; init; }

    [JsonPropertyName("strike_period")]
    public string? StrikePeriod { get; init; }

    [JsonPropertyName("markets")]
    public List<KalshiMarketDto>? Markets { get; init; }
}

// ─── Markets ───
public record KalshiMarketsResponse
{
    [JsonPropertyName("markets")]
    public List<KalshiMarketDto> Markets { get; init; } = [];

    [JsonPropertyName("cursor")]
    public string? Cursor { get; init; }
}

public record KalshiMarketDto
{
    [JsonPropertyName("ticker")]
    public string Ticker { get; init; } = string.Empty;

    [JsonPropertyName("event_ticker")]
    public string? EventTicker { get; init; }

    [JsonPropertyName("market_id")]
    public string? MarketId { get; init; }

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("subtitle")]
    public string? Subtitle { get; init; }

    [JsonPropertyName("yes_bid")]
    public int? YesBid { get; init; }

    [JsonPropertyName("yes_ask")]
    public int? YesAsk { get; init; }

    [JsonPropertyName("no_bid")]
    public int? NoBid { get; init; }

    [JsonPropertyName("no_ask")]
    public int? NoAsk { get; init; }

    [JsonPropertyName("last_price")]
    public int? LastPrice { get; init; }

    [JsonPropertyName("volume")]
    public int? Volume { get; init; }

    [JsonPropertyName("volume_24h")]
    public int? Volume24h { get; init; }

    [JsonPropertyName("open_interest")]
    public int? OpenInterest { get; init; }

    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonPropertyName("result")]
    public string? Result { get; init; }

    [JsonPropertyName("settlement_timer_seconds")]
    public int? SettlementTimerSeconds { get; init; }

    [JsonPropertyName("open_time")]
    public string? OpenTime { get; init; }

    [JsonPropertyName("close_time")]
    public string? CloseTime { get; init; }

    [JsonPropertyName("expiration_time")]
    public string? ExpirationTime { get; init; }

    [JsonPropertyName("settlement_value")]
    public JsonElement? SettlementValue { get; init; }

    [JsonPropertyName("latest_expiration_time")]
    public string? LatestExpirationTime { get; init; }

    [JsonPropertyName("category")]
    public string? Category { get; init; }

    [JsonPropertyName("risk_limit_cents")]
    public int? RiskLimitCents { get; init; }

    [JsonPropertyName("strike_type")]
    public string? StrikeType { get; init; }

    [JsonPropertyName("floor_strike")]
    public double? FloorStrike { get; init; }

    [JsonPropertyName("cap_strike")]
    public double? CapStrike { get; init; }
}

// ─── Single market wrapper ───
public record KalshiMarketResponse
{
    [JsonPropertyName("market")]
    public KalshiMarketDto Market { get; init; } = null!;
}

// ─── Orderbook ───
public record KalshiOrderbookDto
{
    [JsonPropertyName("orderbook")]
    public KalshiOrderbookData? Orderbook { get; init; }
}

public record KalshiOrderbookData
{
    [JsonPropertyName("ticker")]
    public string? Ticker { get; init; }

    [JsonPropertyName("yes")]
    public List<List<int>>? Yes { get; init; }

    [JsonPropertyName("no")]
    public List<List<int>>? No { get; init; }
}

// ─── Trades ───
public record KalshiTradesResponse
{
    [JsonPropertyName("trades")]
    public List<KalshiTradeDto> Trades { get; init; } = [];

    [JsonPropertyName("cursor")]
    public string? Cursor { get; init; }
}

public record KalshiTradeDto
{
    [JsonPropertyName("trade_id")]
    public string? TradeId { get; init; }

    [JsonPropertyName("ticker")]
    public string? Ticker { get; init; }

    [JsonPropertyName("created_time")]
    public string? CreatedTime { get; init; }

    [JsonPropertyName("yes_price")]
    public int? YesPrice { get; init; }

    [JsonPropertyName("no_price")]
    public int? NoPrice { get; init; }

    [JsonPropertyName("count")]
    public int? Count { get; init; }

    [JsonPropertyName("taker_side")]
    public string? TakerSide { get; init; }
}

// ─── Candlesticks ───
public record KalshiCandlesticksResponse
{
    [JsonPropertyName("candlesticks")]
    public List<KalshiCandlestickDto> Candlesticks { get; init; } = [];
}

public record KalshiCandlestickOhlc
{
    [JsonPropertyName("open")]
    public int? Open { get; init; }

    [JsonPropertyName("high")]
    public int? High { get; init; }

    [JsonPropertyName("low")]
    public int? Low { get; init; }

    [JsonPropertyName("close")]
    public int? Close { get; init; }

    [JsonPropertyName("mean")]
    public int? Mean { get; init; }
}

public record KalshiCandlestickDto
{
    [JsonPropertyName("end_period_ts")]
    public long EndPeriodTs { get; init; }

    [JsonPropertyName("price")]
    public KalshiCandlestickOhlc? Price { get; init; }

    [JsonPropertyName("volume")]
    public int? Volume { get; init; }

    [JsonPropertyName("yes_ask")]
    public KalshiCandlestickOhlc? YesAsk { get; init; }

    [JsonPropertyName("yes_bid")]
    public KalshiCandlestickOhlc? YesBid { get; init; }

    [JsonPropertyName("open_interest")]
    public int? OpenInterest { get; init; }
}
