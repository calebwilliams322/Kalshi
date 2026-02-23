namespace SportsOptions.Domain.Entities;

using SportsOptions.Domain.Enums;

public class ProbabilityPath
{
    public long Id { get; set; }
    public int MarketId { get; set; }
    public DateTimeOffset T { get; set; }
    public decimal? Tau { get; set; }
    public decimal? TauFraction { get; set; }
    public decimal P { get; set; }
    public decimal? LogitP { get; set; }
    public decimal? LogOdds { get; set; }
    public decimal? Dp { get; set; }
    public decimal? DpSquared { get; set; }
    public decimal? DLogit { get; set; }
    public decimal? RealizedVol20 { get; set; }
    public decimal? RealizedVol50 { get; set; }
    public DataRegime? DataRegime { get; set; }
    public string? ResampleInterval { get; set; }

    public Market Market { get; set; } = null!;
}
