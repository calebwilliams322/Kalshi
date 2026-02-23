namespace SportsOptions.Domain.Entities;

public class OrderbookSnapshot
{
    public long Id { get; set; }
    public int MarketId { get; set; }
    public DateTimeOffset CapturedAt { get; set; }
    public string Bids { get; set; } = "{}";
    public string Asks { get; set; } = "{}";
    public int? BidDepth { get; set; }
    public int? AskDepth { get; set; }
    public decimal? WeightedMid { get; set; }
    public string Metadata { get; set; } = "{}";

    public Market Market { get; set; } = null!;
}
