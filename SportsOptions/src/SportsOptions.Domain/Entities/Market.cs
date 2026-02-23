namespace SportsOptions.Domain.Entities;

using SportsOptions.Domain.Enums;

public class Market
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string? KalshiTicker { get; set; }
    public string? KalshiMarketId { get; set; }
    public MarketType MarketType { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public decimal? Threshold { get; set; }
    public string? ThresholdUnit { get; set; }
    public int? PlayerId { get; set; }
    public string? StatType { get; set; }
    public int? TeamId { get; set; }
    public decimal? YesAsk { get; set; }
    public decimal? YesBid { get; set; }
    public decimal? NoAsk { get; set; }
    public decimal? NoBid { get; set; }
    public decimal? LastPrice { get; set; }
    public int Volume { get; set; }
    public int OpenInterest { get; set; }
    public MarketStatus Status { get; set; } = MarketStatus.NotYetOpen;
    public DateTimeOffset? SettledAt { get; set; }
    public short? SettlementValue { get; set; }
    public DateTimeOffset? OpenTime { get; set; }
    public DateTimeOffset? CloseTime { get; set; }
    public DateTimeOffset? ExpirationTime { get; set; }
    public bool CandlesticksBackfilled { get; set; }
    public DateTimeOffset? LastPolledAt { get; set; }
    public bool ProbabilityPathsBuilt { get; set; }
    public string Metadata { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Event Event { get; set; } = null!;
    public Player? Player { get; set; }
    public Team? Team { get; set; }
    public ICollection<MarketSnapshot> Snapshots { get; set; } = new List<MarketSnapshot>();
    public ICollection<Candlestick> Candlesticks { get; set; } = new List<Candlestick>();
    public ICollection<Trade> Trades { get; set; } = new List<Trade>();
    public ICollection<OrderbookSnapshot> OrderbookSnapshots { get; set; } = new List<OrderbookSnapshot>();
}
