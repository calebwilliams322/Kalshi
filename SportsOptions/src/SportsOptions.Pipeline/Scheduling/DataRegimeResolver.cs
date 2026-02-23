using SportsOptions.Domain.Entities;
using SportsOptions.Domain.Enums;

namespace SportsOptions.Pipeline.Scheduling;

public static class DataRegimeResolver
{
    public static DataRegime Resolve(Market market, DateTimeOffset now)
    {
        var title = market.Title?.ToLowerInvariant() ?? "";
        var ticker = market.KalshiTicker?.ToUpperInvariant() ?? "";

        // Player prop detection
        if (ticker.Contains("PTS") || ticker.Contains("PROP") || ticker.Contains("REB") || ticker.Contains("AST") ||
            title.Contains("points") || title.Contains("rebounds") || title.Contains("assists") ||
            title.Contains("yards") || title.Contains("touchdowns") || title.Contains("strikeouts"))
        {
            return DataRegime.PlayerProp;
        }

        // Futures: market lifetime > 7 days
        if (market.OpenTime.HasValue && market.ExpirationTime.HasValue)
        {
            var lifetime = market.ExpirationTime.Value - market.OpenTime.Value;
            if (lifetime.TotalDays > 7)
                return DataRegime.Futures;
        }

        // Live: time to expiry < 3 hours
        if (market.ExpirationTime.HasValue)
        {
            var timeToExpiry = market.ExpirationTime.Value - now;
            if (timeToExpiry.TotalHours < 3 && timeToExpiry.TotalSeconds > 0)
                return DataRegime.Live;
        }

        return DataRegime.PreGame;
    }

    public static int? ComputeTimeToExpirySec(Market market, DateTimeOffset now)
    {
        if (!market.ExpirationTime.HasValue) return null;
        var diff = market.ExpirationTime.Value - now;
        return Math.Max(0, (int)diff.TotalSeconds);
    }
}
