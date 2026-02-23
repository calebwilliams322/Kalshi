using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SportsOptions.KalshiClient.Dtos;

namespace SportsOptions.KalshiClient;

public class KalshiApiClient : IKalshiApiClient
{
    private readonly HttpClient _http;
    private readonly KalshiClientOptions _options;
    private readonly ILogger<KalshiApiClient> _logger;
    private static readonly SemaphoreSlim _throttle = new(1, 1);
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public KalshiApiClient(HttpClient http, IOptions<KalshiClientOptions> options, ILogger<KalshiApiClient> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    // One request at a time, 100ms apart = 10 req/sec max. Limit is 20.
    private async Task<T?> GetAsync<T>(string url, CancellationToken ct)
    {
        await _throttle.WaitAsync(ct);
        try
        {
            await Task.Delay(250, ct);
            return await _http.GetFromJsonAsync<T>(url, JsonOptions, ct);
        }
        finally
        {
            _throttle.Release();
        }
    }

    public async IAsyncEnumerable<KalshiSeriesDto> GetSeriesAsync(
        string? category = null,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var cursor = (string?)null;
        do
        {
            var url = BuildUrl("series", ("category", category), ("cursor", cursor), ("limit", _options.PageSize.ToString()));
            var response = await GetAsync<KalshiSeriesResponse>(url, ct);
            if (response is null) yield break;

            foreach (var item in response.Series)
                yield return item;

            cursor = string.IsNullOrEmpty(response.Cursor) ? null : response.Cursor;
        } while (cursor is not null);
    }

    public async IAsyncEnumerable<KalshiEventDto> GetEventsAsync(
        string? seriesTicker = null,
        string? status = null,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var cursor = (string?)null;
        do
        {
            var url = BuildUrl("events", ("series_ticker", seriesTicker), ("status", status), ("with_nested_markets", "true"), ("cursor", cursor), ("limit", _options.PageSize.ToString()));
            var response = await GetAsync<KalshiEventsResponse>(url, ct);
            if (response is null) yield break;

            foreach (var item in response.Events)
                yield return item;

            cursor = string.IsNullOrEmpty(response.Cursor) ? null : response.Cursor;
        } while (cursor is not null);
    }

    public async IAsyncEnumerable<KalshiMarketDto> GetMarketsAsync(
        string? seriesTicker = null,
        string? eventTicker = null,
        string? status = null,
        long? minCloseTs = null,
        long? maxCloseTs = null,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var cursor = (string?)null;
        do
        {
            var url = BuildUrl("markets", ("series_ticker", seriesTicker), ("event_ticker", eventTicker), ("status", status), ("min_close_ts", minCloseTs?.ToString()), ("max_close_ts", maxCloseTs?.ToString()), ("cursor", cursor), ("limit", _options.PageSize.ToString()));
            var response = await GetAsync<KalshiMarketsResponse>(url, ct);
            if (response is null) yield break;

            foreach (var item in response.Markets)
                yield return item;

            cursor = string.IsNullOrEmpty(response.Cursor) ? null : response.Cursor;
        } while (cursor is not null);
    }

    public async Task<KalshiMarketDto?> GetMarketAsync(string ticker, CancellationToken ct = default)
    {
        var url = $"markets/{Uri.EscapeDataString(ticker)}";
        var response = await GetAsync<KalshiMarketResponse>(url, ct);
        return response?.Market;
    }

    public async Task<KalshiOrderbookData?> GetOrderbookAsync(string ticker, int? depth = null, CancellationToken ct = default)
    {
        var url = BuildUrl($"markets/{Uri.EscapeDataString(ticker)}/orderbook", ("depth", depth?.ToString()));
        var response = await GetAsync<KalshiOrderbookDto>(url, ct);
        return response?.Orderbook;
    }

    public async IAsyncEnumerable<KalshiTradeDto> GetTradesAsync(
        string? ticker = null,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var cursor = (string?)null;
        do
        {
            var url = BuildUrl("trades", ("ticker", ticker), ("cursor", cursor), ("limit", _options.PageSize.ToString()));
            var response = await GetAsync<KalshiTradesResponse>(url, ct);
            if (response is null) yield break;

            foreach (var item in response.Trades)
                yield return item;

            cursor = string.IsNullOrEmpty(response.Cursor) ? null : response.Cursor;
        } while (cursor is not null);
    }

    public async Task<IReadOnlyList<KalshiCandlestickDto>> GetCandlesticksAsync(
        string seriesTicker, string ticker,
        long? startTs = null, long? endTs = null,
        int periodInterval = 60,
        CancellationToken ct = default)
    {
        var url = BuildUrl(
            $"series/{Uri.EscapeDataString(seriesTicker)}/markets/{Uri.EscapeDataString(ticker)}/candlesticks",
            ("start_ts", startTs?.ToString()),
            ("end_ts", endTs?.ToString()),
            ("period_interval", periodInterval.ToString()));
        var response = await GetAsync<KalshiCandlesticksResponse>(url, ct);
        return response?.Candlesticks ?? [];
    }

    private static string BuildUrl(string path, params (string key, string? value)[] queryParams)
    {
        var pairs = queryParams
            .Where(p => p.value is not null)
            .Select(p => $"{Uri.EscapeDataString(p.key)}={Uri.EscapeDataString(p.value!)}");

        var query = string.Join("&", pairs);
        return string.IsNullOrEmpty(query) ? path : $"{path}?{query}";
    }
}
