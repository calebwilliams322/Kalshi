using SportsOptions.KalshiClient.Dtos;

namespace SportsOptions.KalshiClient;

public interface IKalshiApiClient
{
    IAsyncEnumerable<KalshiSeriesDto> GetSeriesAsync(string? category = null, CancellationToken ct = default);
    IAsyncEnumerable<KalshiEventDto> GetEventsAsync(string? seriesTicker = null, string? status = null, CancellationToken ct = default);
    IAsyncEnumerable<KalshiMarketDto> GetMarketsAsync(string? seriesTicker = null, string? eventTicker = null, string? status = null, long? minCloseTs = null, long? maxCloseTs = null, CancellationToken ct = default);
    Task<KalshiMarketDto?> GetMarketAsync(string ticker, CancellationToken ct = default);
    Task<KalshiOrderbookData?> GetOrderbookAsync(string ticker, int? depth = null, CancellationToken ct = default);
    IAsyncEnumerable<KalshiTradeDto> GetTradesAsync(string? ticker = null, CancellationToken ct = default);
    Task<IReadOnlyList<KalshiCandlestickDto>> GetCandlesticksAsync(string seriesTicker, string ticker, long? startTs = null, long? endTs = null, int periodInterval = 60, CancellationToken ct = default);
}
