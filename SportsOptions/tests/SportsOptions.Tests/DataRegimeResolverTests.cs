using SportsOptions.Domain.Entities;
using SportsOptions.Domain.Enums;
using SportsOptions.Pipeline.Scheduling;
using Xunit;

namespace SportsOptions.Tests;

public class DataRegimeResolverTests
{
    private static readonly DateTimeOffset Now = new(2025, 6, 15, 12, 0, 0, TimeSpan.Zero);

    // ─── Player Prop Detection by Ticker ───

    [Theory]
    [InlineData("NBA-PTS-LEBRON-O25")]
    [InlineData("NFL-PROP-MAHOMES")]
    [InlineData("NBA-REB-JOKIC-O10")]
    [InlineData("NBA-AST-TRAE-O8")]
    public void Resolve_TickerContainsPlayerPropKeyword_ReturnsPlayerProp(string ticker)
    {
        var market = new Market
        {
            KalshiTicker = ticker,
            Title = "Some generic title",
            OpenTime = Now.AddDays(-1),
            ExpirationTime = Now.AddDays(1),
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.PlayerProp, result);
    }

    // ─── Player Prop Detection by Title ───

    [Theory]
    [InlineData("LeBron James over 25.5 points")]
    [InlineData("Jokic total rebounds")]
    [InlineData("Trae Young assists tonight")]
    [InlineData("Patrick Mahomes passing yards")]
    [InlineData("Kelce anytime touchdowns")]
    [InlineData("Nola strikeouts over 6.5")]
    public void Resolve_TitleContainsPlayerPropKeyword_ReturnsPlayerProp(string title)
    {
        var market = new Market
        {
            KalshiTicker = "GENERIC-TICKER",
            Title = title,
            OpenTime = Now.AddDays(-1),
            ExpirationTime = Now.AddDays(1),
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.PlayerProp, result);
    }

    // ─── Futures Detection: Market Lifetime > 7 Days ───

    [Fact]
    public void Resolve_MarketLifetimeOver7Days_ReturnsFutures()
    {
        var market = new Market
        {
            KalshiTicker = "NBA-CHAMP-2025",
            Title = "Who will win the NBA championship?",
            OpenTime = Now.AddDays(-30),
            ExpirationTime = Now.AddDays(60),
        };

        // "win the" in title triggers Moneyline in InferMarketType but that
        // is irrelevant here; DataRegimeResolver checks ticker first, then lifetime.
        // "championship" is not a PlayerProp keyword, so it falls through to
        // the futures check based on lifetime.
        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.Futures, result);
    }

    [Fact]
    public void Resolve_MarketLifetimeExactly7Days_ReturnsPreGameNotFutures()
    {
        var market = new Market
        {
            KalshiTicker = "NBA-ML-LAKERS",
            Title = "Will Lakers win?",
            OpenTime = Now,
            ExpirationTime = Now.AddDays(7), // exactly 7 days = not > 7
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        // 7 days is not > 7, and time-to-expiry is 7 days (not < 3 hours),
        // so it should fall through to PreGame.
        Assert.Equal(DataRegime.PreGame, result);
    }

    [Fact]
    public void Resolve_MarketLifetime8Days_ReturnsFutures()
    {
        var market = new Market
        {
            KalshiTicker = "NBA-ML-LAKERS",
            Title = "Will Lakers win?",
            OpenTime = Now.AddDays(-1),
            ExpirationTime = Now.AddDays(8),
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.Futures, result);
    }

    // ─── Live Detection: Time to Expiry < 3 Hours ───

    [Fact]
    public void Resolve_TimeToExpiryUnder3Hours_ReturnsLive()
    {
        var market = new Market
        {
            KalshiTicker = "NBA-ML-LAKERS",
            Title = "Will Lakers win?",
            OpenTime = Now.AddHours(-4),
            ExpirationTime = Now.AddHours(2), // 2 hours from now, lifetime = 6 hours (not > 7 days)
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.Live, result);
    }

    [Fact]
    public void Resolve_TimeToExpiryExactly3Hours_ReturnsPreGameNotLive()
    {
        var market = new Market
        {
            KalshiTicker = "NBA-ML-LAKERS",
            Title = "Will Lakers win?",
            OpenTime = Now.AddHours(-4),
            ExpirationTime = Now.AddHours(3), // exactly 3 hours = not < 3
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.PreGame, result);
    }

    [Fact]
    public void Resolve_TimeToExpiryNegative_ReturnsPreGame()
    {
        // The condition requires TotalSeconds > 0 as well as TotalHours < 3,
        // so an already-expired market should not be classified as Live.
        var market = new Market
        {
            KalshiTicker = "NBA-ML-LAKERS",
            Title = "Will Lakers win?",
            OpenTime = Now.AddHours(-5),
            ExpirationTime = Now.AddHours(-1), // already expired
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.PreGame, result);
    }

    [Fact]
    public void Resolve_TimeToExpiry1Minute_ReturnsLive()
    {
        var market = new Market
        {
            KalshiTicker = "NBA-ML-LAKERS",
            Title = "Will Lakers win?",
            OpenTime = Now.AddHours(-3),
            ExpirationTime = Now.AddMinutes(1),
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.Live, result);
    }

    // ─── Default to PreGame ───

    [Fact]
    public void Resolve_NoSpecialConditions_ReturnsPreGame()
    {
        var market = new Market
        {
            KalshiTicker = "NBA-ML-LAKERS",
            Title = "Will Lakers win?",
            OpenTime = Now.AddHours(-12),
            ExpirationTime = Now.AddHours(12),
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.PreGame, result);
    }

    [Fact]
    public void Resolve_NullOpenAndExpirationTime_ReturnsPreGame()
    {
        var market = new Market
        {
            KalshiTicker = "NBA-ML-LAKERS",
            Title = "Will Lakers win?",
            OpenTime = null,
            ExpirationTime = null,
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.PreGame, result);
    }

    [Fact]
    public void Resolve_NullTickerAndTitle_ReturnsPreGame()
    {
        var market = new Market
        {
            KalshiTicker = null,
            Title = null!,
            OpenTime = Now.AddHours(-12),
            ExpirationTime = Now.AddHours(12),
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.PreGame, result);
    }

    // ─── Priority: PlayerProp takes precedence over Futures/Live ───

    [Fact]
    public void Resolve_PlayerPropKeywordWithLongLifetime_ReturnsPlayerPropNotFutures()
    {
        var market = new Market
        {
            KalshiTicker = "NBA-PTS-LEBRON-O25",
            Title = "LeBron points over 25.5",
            OpenTime = Now.AddDays(-30),
            ExpirationTime = Now.AddDays(60),
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.PlayerProp, result);
    }

    [Fact]
    public void Resolve_PlayerPropKeywordWithShortExpiry_ReturnsPlayerPropNotLive()
    {
        var market = new Market
        {
            KalshiTicker = "NBA-PTS-LEBRON-O25",
            Title = "LeBron points over 25.5",
            OpenTime = Now.AddHours(-4),
            ExpirationTime = Now.AddMinutes(30),
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.PlayerProp, result);
    }

    // ─── Priority: Futures takes precedence over Live ───

    [Fact]
    public void Resolve_LongLifetimeAndShortExpiry_ReturnsFuturesNotLive()
    {
        // A futures market that is about to expire (unlikely but tests priority)
        var market = new Market
        {
            KalshiTicker = "NBA-SEASON-WIN",
            Title = "Season win totals",
            OpenTime = Now.AddDays(-60),
            ExpirationTime = Now.AddHours(1),
        };

        var result = DataRegimeResolver.Resolve(market, Now);

        Assert.Equal(DataRegime.Futures, result);
    }

    // ─── ComputeTimeToExpirySec ───

    [Fact]
    public void ComputeTimeToExpirySec_ReturnsCorrectSeconds()
    {
        var market = new Market
        {
            ExpirationTime = Now.AddHours(2),
        };

        var result = DataRegimeResolver.ComputeTimeToExpirySec(market, Now);

        Assert.NotNull(result);
        Assert.Equal(7200, result.Value);
    }

    [Fact]
    public void ComputeTimeToExpirySec_NoExpiration_ReturnsNull()
    {
        var market = new Market
        {
            ExpirationTime = null,
        };

        var result = DataRegimeResolver.ComputeTimeToExpirySec(market, Now);

        Assert.Null(result);
    }

    [Fact]
    public void ComputeTimeToExpirySec_PastExpiration_ReturnsZero()
    {
        var market = new Market
        {
            ExpirationTime = Now.AddHours(-1),
        };

        var result = DataRegimeResolver.ComputeTimeToExpirySec(market, Now);

        Assert.NotNull(result);
        Assert.Equal(0, result.Value);
    }

    [Fact]
    public void ComputeTimeToExpirySec_ExactlyNow_ReturnsZero()
    {
        var market = new Market
        {
            ExpirationTime = Now,
        };

        var result = DataRegimeResolver.ComputeTimeToExpirySec(market, Now);

        Assert.NotNull(result);
        Assert.Equal(0, result.Value);
    }

    [Fact]
    public void ComputeTimeToExpirySec_30MinutesAway_Returns1800()
    {
        var market = new Market
        {
            ExpirationTime = Now.AddMinutes(30),
        };

        var result = DataRegimeResolver.ComputeTimeToExpirySec(market, Now);

        Assert.NotNull(result);
        Assert.Equal(1800, result.Value);
    }
}
