namespace SportsOptions.Domain.Entities;

public class Trade
{
    public long Id { get; set; }
    public int MarketId { get; set; }
    public string? KalshiTradeId { get; set; }
    public DateTimeOffset TradedAt { get; set; }
    public decimal Price { get; set; }
    public int Count { get; set; } = 1;
    public string? Side { get; set; }
    public string? TakerSide { get; set; }
    public string Metadata { get; set; } = "{}";

    public Market Market { get; set; } = null!;
}
