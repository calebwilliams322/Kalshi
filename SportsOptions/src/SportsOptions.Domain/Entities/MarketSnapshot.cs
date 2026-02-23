namespace SportsOptions.Domain.Entities;

using SportsOptions.Domain.Enums;

public class MarketSnapshot
{
    public long Id { get; set; }
    public int MarketId { get; set; }
    public DateTimeOffset CapturedAt { get; set; }
    public decimal? YesAsk { get; set; }
    public decimal? YesBid { get; set; }
    public decimal? NoAsk { get; set; }
    public decimal? NoBid { get; set; }
    public decimal? MidPrice { get; set; }
    public decimal? Spread { get; set; }
    public int? Volume { get; set; }
    public int? VolumeDelta { get; set; }
    public int? OpenInterest { get; set; }
    public DataRegime? DataRegime { get; set; }
    public decimal? LogitMid { get; set; }
    public int? TimeToExpirySec { get; set; }
    public string Metadata { get; set; } = "{}";

    public Market Market { get; set; } = null!;
}
