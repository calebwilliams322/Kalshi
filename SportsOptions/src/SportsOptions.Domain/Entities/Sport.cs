namespace SportsOptions.Domain.Entities;

using SportsOptions.Domain.Enums;

public class Sport
{
    public int Id { get; set; }
    public SportType Code { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public string? CurrentSeason { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<Team> Teams { get; set; } = new List<Team>();
    public ICollection<Player> Players { get; set; } = new List<Player>();
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
