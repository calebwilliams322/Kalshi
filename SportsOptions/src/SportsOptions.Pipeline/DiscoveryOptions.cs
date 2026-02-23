namespace SportsOptions.Pipeline;

public class DiscoveryOptions
{
    public const string SectionName = "Discovery";
    public double IntervalMinutes { get; set; } = 15;
    public List<string> SeriesFilter { get; set; } = [];
}
