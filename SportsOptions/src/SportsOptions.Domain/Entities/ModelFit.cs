namespace SportsOptions.Domain.Entities;

using SportsOptions.Domain.Enums;

public class ModelFit
{
    public int Id { get; set; }
    public int? MarketId { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public string? ModelVersion { get; set; }
    public string Parameters { get; set; } = "{}";
    public decimal? LogLikelihood { get; set; }
    public decimal? Aic { get; set; }
    public decimal? Bic { get; set; }
    public int? NObservations { get; set; }
    public string? ResidualStats { get; set; }
    public DateTimeOffset? FitStart { get; set; }
    public DateTimeOffset? FitEnd { get; set; }
    public DataRegime? DataRegime { get; set; }
    public SportType? SportCode { get; set; }
    public MarketType? MarketTypeFilter { get; set; }
    public string? Notes { get; set; }
    public string Metadata { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Market? Market { get; set; }
}
