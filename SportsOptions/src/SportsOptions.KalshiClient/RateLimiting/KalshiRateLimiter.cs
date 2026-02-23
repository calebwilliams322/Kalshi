using System.Threading.RateLimiting;

namespace SportsOptions.KalshiClient.RateLimiting;

public sealed class KalshiRateLimiter : IDisposable
{
    private readonly TokenBucketRateLimiter _limiter;

    public KalshiRateLimiter(KalshiClientOptions options)
    {
        _limiter = new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
        {
            TokenLimit = options.RateLimitBurstSize,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1),
            TokensPerPeriod = options.RateLimitPermitsPerSecond,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 100,
            AutoReplenishment = true
        });
    }

    public async ValueTask<RateLimitLease> AcquireAsync(CancellationToken ct = default)
    {
        return await _limiter.AcquireAsync(1, ct);
    }

    public void Dispose() => _limiter.Dispose();
}
