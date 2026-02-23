namespace SportsOptions.Domain.Entities;

public class Player
{
    public int Id { get; set; }
    public int SportId { get; set; }
    public int? TeamId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Position { get; set; }
    public string ExternalIds { get; set; } = "{}";
    public bool Active { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Sport Sport { get; set; } = null!;
    public Team? Team { get; set; }
}
