namespace SportsOptions.Pipeline;

public class BackfillOptions
{
    public const string SectionName = "Backfill";

    /// <summary>
    /// Optional filter: only backfill these series tickers. Empty = all sports series.
    /// </summary>
    public List<string> SeriesFilter { get; set; } = [];

    /// <summary>
    /// Candlestick interval in minutes (1, 5, 15, 60).
    /// </summary>
    public int CandlestickIntervalMinutes { get; set; } = 1;

    /// <summary>
    /// Whether to also fetch the trade tape per market.
    /// </summary>
    public bool FetchTrades { get; set; } = false;

    /// <summary>
    /// Maximum number of markets to process per run (-1 = unlimited).
    /// </summary>
    public int MaxMarketsPerRun { get; set; } = -1;

    /// <summary>
    /// Batch size for bulk inserts.
    /// </summary>
    public int BulkInsertBatchSize { get; set; } = 1000;

    /// <summary>
    /// Hours between backfill cycles. 0 = run once and exit.
    /// </summary>
    public double BackfillIntervalHours { get; set; } = 4.0;
}
