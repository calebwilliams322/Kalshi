namespace SportsOptions.Domain.Entities;

public class Team
{
    public int Id { get; set; }
    public int SportId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public string? City { get; set; }
    public string ExternalIds { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Sport Sport { get; set; } = null!;
    public ICollection<Player> Players { get; set; } = new List<Player>();
}
