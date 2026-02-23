namespace SportsOptions.Domain.Entities;

using SportsOptions.Domain.Enums;

public class CollectionConfig
{
    public int Id { get; set; }
    public DataRegime DataRegime { get; set; }
    public int PollIntervalSec { get; set; }
    public string? Description { get; set; }
    public bool Active { get; set; } = true;
    public int? StartOffsetSec { get; set; }
    public int? StopOffsetSec { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
