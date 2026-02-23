using SportsOptions.Domain.Enums;
using SportsOptions.KalshiClient.Dtos;
using SportsOptions.Pipeline.Mapping;
using Xunit;

namespace SportsOptions.Tests;

public class KalshiToEntityMapperTests
{
    // ─── CentsToProbability ───

    [Fact]
    public void CentsToProbability_50_Returns0Point50()
    {
        var result = KalshiToEntityMapper.CentsToProbability(50);
        Assert.Equal(0.50m, result);
    }

    [Fact]
    public void CentsToProbability_1_Returns0Point01()
    {
        var result = KalshiToEntityMapper.CentsToProbability(1);
        Assert.Equal(0.01m, result);
    }

    [Fact]
    public void CentsToProbability_99_Returns0Point99()
    {
        var result = KalshiToEntityMapper.CentsToProbability(99);
        Assert.Equal(0.99m, result);
    }

    [Fact]
    public void CentsToProbability_Null_ReturnsNull()
    {
        var result = KalshiToEntityMapper.CentsToProbability(null);
        Assert.Null(result);
    }

    [Fact]
    public void CentsToProbability_Zero_ReturnsNull()
    {
        var result = KalshiToEntityMapper.CentsToProbability(0);
        Assert.Null(result);
    }

    [Fact]
    public void CentsToProbability_25_Returns0Point25()
    {
        var result = KalshiToEntityMapper.CentsToProbability(25);
        Assert.Equal(0.25m, result);
    }

    [Fact]
    public void CentsToProbability_75_Returns0Point75()
    {
        var result = KalshiToEntityMapper.CentsToProbability(75);
        Assert.Equal(0.75m, result);
    }

    // ─── MapMarket (status mapping via Kalshi API vocabulary) ───

    [Theory]
    [InlineData("active", MarketStatus.Open)]
    [InlineData("open", MarketStatus.Open)]
    [InlineData("closed", MarketStatus.Closed)]
    [InlineData("determined", MarketStatus.Settled)]
    [InlineData("finalized", MarketStatus.Settled)]
    [InlineData("settled", MarketStatus.Settled)]
    [InlineData("initialized", MarketStatus.NotYetOpen)]
    [InlineData("inactive", MarketStatus.NotYetOpen)]
    [InlineData(null, MarketStatus.NotYetOpen)]
    [InlineData("unknown_status", MarketStatus.NotYetOpen)]
    public void MapMarket_StatusMappedCorrectly(string? apiStatus, MarketStatus expected)
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "TEST-TICKER",
            Title = "Test Market",
            Status = apiStatus,
        };

        var market = KalshiToEntityMapper.MapMarket(dto, eventId: 1);

        Assert.Equal(expected, market.Status);
    }

    // ─── LiveSnapshotFromMarketDto ───

    [Fact]
    public void LiveSnapshotFromMarketDto_MidPriceComputedFromYesAskAndYesBid()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = 60,
            YesBid = 40,
            NoAsk = 55,
            NoBid = 35,
            LastPrice = 50,
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 1, DataRegime.Live, timeToExpirySec: 3600);

        // Mid = (YesAsk + YesBid) / 2 = (0.60 + 0.40) / 2 = 0.50
        Assert.Equal(0.50m, snapshot.MidPrice);
    }

    [Fact]
    public void LiveSnapshotFromMarketDto_MidPriceFallsBackToLastPriceWhenAskBidNull()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = null,
            YesBid = null,
            LastPrice = 65,
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 1, DataRegime.PreGame, timeToExpirySec: null);

        // When YesAsk/YesBid are null, mid falls back to LastPrice
        Assert.Equal(0.65m, snapshot.MidPrice);
    }

    [Fact]
    public void LiveSnapshotFromMarketDto_NoAskAndNoBidPopulated()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = 60,
            YesBid = 40,
            NoAsk = 45,
            NoBid = 30,
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 1, DataRegime.Live, timeToExpirySec: 1000);

        Assert.Equal(0.45m, snapshot.NoAsk);
        Assert.Equal(0.30m, snapshot.NoBid);
    }

    [Fact]
    public void LiveSnapshotFromMarketDto_TimeToExpirySecSet()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = 60,
            YesBid = 40,
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 1, DataRegime.Live, timeToExpirySec: 7200);

        Assert.Equal(7200, snapshot.TimeToExpirySec);
    }

    [Fact]
    public void LiveSnapshotFromMarketDto_DataRegimeSet()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = 60,
            YesBid = 40,
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 1, DataRegime.Futures, timeToExpirySec: null);

        Assert.Equal(DataRegime.Futures, snapshot.DataRegime);
    }

    [Fact]
    public void LiveSnapshotFromMarketDto_LogitMidComputed()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = 60,
            YesBid = 40,
            // Mid = (0.60 + 0.40) / 2 = 0.50
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 1, DataRegime.Live, timeToExpirySec: 100);

        // logit(0.5) = ln(0.5/0.5) = ln(1) = 0
        Assert.NotNull(snapshot.LogitMid);
        Assert.Equal(0m, snapshot.LogitMid!.Value, precision: 6);
    }

    [Fact]
    public void LiveSnapshotFromMarketDto_LogitMidForAsymmetricMid()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = 80,
            YesBid = 70,
            // Mid = (0.80 + 0.70) / 2 = 0.75
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 1, DataRegime.Live, timeToExpirySec: 100);

        // logit(0.75) = ln(0.75/0.25) = ln(3) ~ 1.0986
        Assert.NotNull(snapshot.LogitMid);
        Assert.InRange(snapshot.LogitMid!.Value, 1.098m, 1.099m);
    }

    [Fact]
    public void LiveSnapshotFromMarketDto_SpreadComputed()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = 60,
            YesBid = 40,
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 1, DataRegime.Live, timeToExpirySec: 100);

        // Spread = YesAsk - YesBid = 0.60 - 0.40 = 0.20
        Assert.Equal(0.20m, snapshot.Spread);
    }

    [Fact]
    public void LiveSnapshotFromMarketDto_SpreadNullWhenMissingAskOrBid()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = 60,
            YesBid = null,
            LastPrice = 55,
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 1, DataRegime.Live, timeToExpirySec: 100);

        Assert.Null(snapshot.Spread);
    }

    [Fact]
    public void LiveSnapshotFromMarketDto_VolumeAndOpenInterestMapped()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = 60,
            YesBid = 40,
            Volume = 1234,
            OpenInterest = 567,
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 1, DataRegime.Live, timeToExpirySec: 100);

        Assert.Equal(1234, snapshot.Volume);
        Assert.Equal(567, snapshot.OpenInterest);
    }

    [Fact]
    public void LiveSnapshotFromMarketDto_MarketIdSet()
    {
        var dto = new KalshiMarketDto
        {
            Ticker = "NBA-ML-LAKERS",
            YesAsk = 60,
            YesBid = 40,
        };

        var snapshot = KalshiToEntityMapper.LiveSnapshotFromMarketDto(dto, marketId: 42, DataRegime.Live, timeToExpirySec: 100);

        Assert.Equal(42, snapshot.MarketId);
    }

    // ─── CandlestickToSnapshot ───

    [Fact]
    public void CandlestickToSnapshot_MapsCloseValues()
    {
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            YesAsk = new KalshiCandlestickOhlc { Open = 55, High = 65, Low = 45, Close = 60 },
            YesBid = new KalshiCandlestickOhlc { Open = 35, High = 45, Low = 25, Close = 40 },
            Price = new KalshiCandlestickOhlc { Open = 45, High = 55, Low = 35, Close = 50 },
            Volume = 100,
            OpenInterest = 200,
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 5, DataRegime.PreGame);

        // YesAsk uses Close = 60 -> 0.60
        Assert.Equal(0.60m, snapshot.YesAsk);
        // YesBid uses Close = 40 -> 0.40
        Assert.Equal(0.40m, snapshot.YesBid);
        // Mid = (0.60 + 0.40) / 2 = 0.50
        Assert.Equal(0.50m, snapshot.MidPrice);
    }

    [Fact]
    public void CandlestickToSnapshot_MidFallsBackToPriceCloseWhenAskBidNull()
    {
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            YesAsk = null,
            YesBid = null,
            Price = new KalshiCandlestickOhlc { Close = 72 },
            Volume = 50,
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 5);

        Assert.Equal(0.72m, snapshot.MidPrice);
    }

    [Fact]
    public void CandlestickToSnapshot_NoAskAndNoBidAreAlwaysNull()
    {
        // Per the code comment: "Kalshi candlesticks don't include no_ask/no_bid"
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            YesAsk = new KalshiCandlestickOhlc { Close = 60 },
            YesBid = new KalshiCandlestickOhlc { Close = 40 },
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 5);

        Assert.Null(snapshot.NoAsk);
        Assert.Null(snapshot.NoBid);
    }

    [Fact]
    public void CandlestickToSnapshot_CapturedAtFromEndPeriodTs()
    {
        var ts = 1700000000L;
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = ts,
            Price = new KalshiCandlestickOhlc { Close = 50 },
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 1);

        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(ts), snapshot.CapturedAt);
    }

    [Fact]
    public void CandlestickToSnapshot_SpreadComputed()
    {
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            YesAsk = new KalshiCandlestickOhlc { Close = 70 },
            YesBid = new KalshiCandlestickOhlc { Close = 50 },
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 1);

        // Spread = 0.70 - 0.50 = 0.20
        Assert.Equal(0.20m, snapshot.Spread);
    }

    [Fact]
    public void CandlestickToSnapshot_SpreadNullWhenBidOrAskMissing()
    {
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            YesAsk = new KalshiCandlestickOhlc { Close = 70 },
            YesBid = null,
            Price = new KalshiCandlestickOhlc { Close = 65 },
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 1);

        Assert.Null(snapshot.Spread);
    }

    [Fact]
    public void CandlestickToSnapshot_DataRegimeSet()
    {
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            Price = new KalshiCandlestickOhlc { Close = 50 },
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 1, DataRegime.Futures);

        Assert.Equal(DataRegime.Futures, snapshot.DataRegime);
    }

    [Fact]
    public void CandlestickToSnapshot_DataRegimeNullByDefault()
    {
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            Price = new KalshiCandlestickOhlc { Close = 50 },
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 1);

        Assert.Null(snapshot.DataRegime);
    }

    [Fact]
    public void CandlestickToSnapshot_LogitMidComputed()
    {
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            YesAsk = new KalshiCandlestickOhlc { Close = 60 },
            YesBid = new KalshiCandlestickOhlc { Close = 40 },
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 1);

        // Mid = 0.50, logit(0.50) = 0
        Assert.NotNull(snapshot.LogitMid);
        Assert.Equal(0m, snapshot.LogitMid!.Value, precision: 6);
    }

    [Fact]
    public void CandlestickToSnapshot_LogitMidNullWhenMidIsNull()
    {
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            YesAsk = null,
            YesBid = null,
            Price = null,
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 1);

        // All price sources are null, so MidPrice is null, so LogitMid is null
        Assert.Null(snapshot.MidPrice);
        Assert.Null(snapshot.LogitMid);
    }

    [Fact]
    public void CandlestickToSnapshot_VolumeAndOpenInterestMapped()
    {
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            Price = new KalshiCandlestickOhlc { Close = 50 },
            Volume = 999,
            OpenInterest = 888,
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 1);

        Assert.Equal(999, snapshot.Volume);
        Assert.Equal(888, snapshot.OpenInterest);
    }

    [Fact]
    public void CandlestickToSnapshot_MarketIdSet()
    {
        var candle = new KalshiCandlestickDto
        {
            EndPeriodTs = 1700000000,
            Price = new KalshiCandlestickOhlc { Close = 50 },
        };

        var snapshot = KalshiToEntityMapper.CandlestickToSnapshot(candle, marketId: 77);

        Assert.Equal(77, snapshot.MarketId);
    }
}
