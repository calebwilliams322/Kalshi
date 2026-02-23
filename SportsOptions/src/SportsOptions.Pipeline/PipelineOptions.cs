namespace SportsOptions.Pipeline;

public class PipelineOptions
{
    public const string SectionName = "Pipeline";

    public bool EnableLivePolling { get; set; } = true;
    public int LivePollTickIntervalSec { get; set; } = 5;
    public int MaxPollsPerTick { get; set; } = 3;
}
