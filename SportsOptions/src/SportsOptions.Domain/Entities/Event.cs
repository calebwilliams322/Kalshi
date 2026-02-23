namespace SportsOptions.Domain.Entities;

using SportsOptions.Domain.Enums;

public class Event
{
    public int Id { get; set; }
    public int SportId { get; set; }
    public string? KalshiEventTicker { get; set; }
    public string? KalshiSeries { get; set; }
    public string Title { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public DataRegime DataRegime { get; set; }
    public string? Season { get; set; }
    public int? HomeTeamId { get; set; }
    public int? AwayTeamId { get; set; }
    public DateTimeOffset? ScheduledStart { get; set; }
    public DateTimeOffset? ScheduledEnd { get; set; }
    public DateTimeOffset? MarketOpenTime { get; set; }
    public DateTimeOffset? MarketCloseTime { get; set; }
    public MarketStatus Status { get; set; } = MarketStatus.NotYetOpen;
    public string Metadata { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Sport Sport { get; set; } = null!;
    public Team? HomeTeam { get; set; }
    public Team? AwayTeam { get; set; }
    public ICollection<Market> Markets { get; set; } = new List<Market>();
    public ICollection<InformationEvent> InformationEvents { get; set; } = new List<InformationEvent>();
}
