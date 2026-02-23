namespace SportsOptions.Domain.Entities;

using SportsOptions.Domain.Enums;

public class Candlestick
{
    public long Id { get; set; }
    public int MarketId { get; set; }
    public DateTimeOffset PeriodEnd { get; set; }
    public int IntervalMinutes { get; set; }

    // Price OHLC (probabilities 0.00–1.00)
    public decimal? PriceOpen { get; set; }
    public decimal? PriceHigh { get; set; }
    public decimal? PriceLow { get; set; }
    public decimal? PriceClose { get; set; }

    // Yes Ask OHLC
    public decimal? YesAskOpen { get; set; }
    public decimal? YesAskHigh { get; set; }
    public decimal? YesAskLow { get; set; }
    public decimal? YesAskClose { get; set; }

    // Yes Bid OHLC
    public decimal? YesBidOpen { get; set; }
    public decimal? YesBidHigh { get; set; }
    public decimal? YesBidLow { get; set; }
    public decimal? YesBidClose { get; set; }

    public int? Volume { get; set; }
    public int? OpenInterest { get; set; }
    public DataRegime? DataRegime { get; set; }
    public int? TimeToExpirySec { get; set; }

    public Market Market { get; set; } = null!;
}
