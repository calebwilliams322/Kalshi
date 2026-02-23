namespace SportsOptions.Domain.Interfaces;

using SportsOptions.Domain.Entities;

public interface IBulkInsertService
{
    Task BulkInsertSnapshotsAsync(IReadOnlyList<MarketSnapshot> snapshots, CancellationToken ct = default);
    Task BulkInsertTradesAsync(IReadOnlyList<Trade> trades, CancellationToken ct = default);
    Task BulkInsertProbabilityPathsAsync(IReadOnlyList<ProbabilityPath> paths, CancellationToken ct = default);
    Task BulkInsertCandlesticksAsync(IReadOnlyList<Candlestick> candlesticks, CancellationToken ct = default);
}
