namespace SportsOptions.KalshiClient;

public class KalshiClientOptions
{
    public const string SectionName = "Kalshi";

    public string BaseUrl { get; set; } = "https://api.elections.kalshi.com/trade-api/v2/";
    public int RateLimitPermitsPerSecond { get; set; } = 10;
    public int RateLimitBurstSize { get; set; } = 20;
    public int PageSize { get; set; } = 200;
    public int TimeoutSeconds { get; set; } = 30;
}
