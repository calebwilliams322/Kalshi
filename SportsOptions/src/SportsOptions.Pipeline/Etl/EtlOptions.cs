namespace SportsOptions.Pipeline.Etl;

public class EtlOptions
{
    public const string SectionName = "Etl";

    public double IntervalHours { get; set; } = 6.0;
    public List<string> ResampleIntervals { get; set; } = ["5min"];
    public int MinSnapshotsRequired { get; set; } = 10;
    public int MaxMarketsPerRun { get; set; } = -1;
    public int BulkInsertBatchSize { get; set; } = 5000;
}
