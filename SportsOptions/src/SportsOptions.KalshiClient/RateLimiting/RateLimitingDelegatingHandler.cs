namespace SportsOptions.KalshiClient.RateLimiting;

public class RateLimitingDelegatingHandler : DelegatingHandler
{
    private readonly KalshiRateLimiter _rateLimiter;

    public RateLimitingDelegatingHandler(KalshiRateLimiter rateLimiter)
    {
        _rateLimiter = rateLimiter;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var lease = await _rateLimiter.AcquireAsync(cancellationToken);

            var response = await base.SendAsync(CloneRequest(request), cancellationToken);

            if (response.StatusCode != System.Net.HttpStatusCode.TooManyRequests)
                return response;

            // 429 — wait and retry
            response.Dispose();
            await Task.Delay(TimeSpan.FromSeconds(2 * (attempt + 1)), cancellationToken);
        }

        // Final attempt
        using var finalLease = await _rateLimiter.AcquireAsync(cancellationToken);
        return await base.SendAsync(CloneRequest(request), cancellationToken);
    }

    private static HttpRequestMessage CloneRequest(HttpRequestMessage original)
    {
        var clone = new HttpRequestMessage(original.Method, original.RequestUri);
        clone.Version = original.Version;
        if (original.Content != null)
            clone.Content = original.Content;
        foreach (var header in original.Headers)
            clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
        return clone;
    }
}
