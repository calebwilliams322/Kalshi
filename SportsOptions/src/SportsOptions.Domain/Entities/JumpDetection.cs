namespace SportsOptions.Domain.Entities;

public class JumpDetection
{
    public long Id { get; set; }
    public int MarketId { get; set; }
    public DateTimeOffset DetectedAt { get; set; }
    public decimal JumpSize { get; set; }
    public decimal? PreJumpPrice { get; set; }
    public decimal? PostJumpPrice { get; set; }
    public decimal? LogitJumpSize { get; set; }
    public string Method { get; set; } = string.Empty;
    public decimal? TestStatistic { get; set; }
    public decimal? PValue { get; set; }
    public int? InfoEventId { get; set; }
    public int? TimeToInfoSec { get; set; }
    public string Metadata { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Market Market { get; set; } = null!;
    public InformationEvent? InfoEvent { get; set; }
}
