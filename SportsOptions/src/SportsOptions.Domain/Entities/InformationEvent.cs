namespace SportsOptions.Domain.Entities;

public class InformationEvent
{
    public int Id { get; set; }
    public int? EventId { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public string InfoType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Severity { get; set; }
    public int? HomeScore { get; set; }
    public int? AwayScore { get; set; }
    public string? GameClock { get; set; }
    public int? Period { get; set; }
    public string? Source { get; set; }
    public string? SourceUrl { get; set; }
    public int? PlayerId { get; set; }
    public int? TeamId { get; set; }
    public string Metadata { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Event? Event { get; set; }
    public Player? Player { get; set; }
    public Team? Team { get; set; }
}
