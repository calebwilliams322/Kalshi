using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class CandlestickConfiguration : IEntityTypeConfiguration<Candlestick>
{
    public void Configure(EntityTypeBuilder<Candlestick> builder)
    {
        builder.ToTable("candlesticks");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(c => c.MarketId).HasColumnName("market_id");
        builder.Property(c => c.PeriodEnd).HasColumnName("period_end").IsRequired();
        builder.Property(c => c.IntervalMinutes).HasColumnName("interval_minutes").IsRequired();

        // Price OHLC
        builder.Property(c => c.PriceOpen).HasColumnName("price_open").HasPrecision(5, 4);
        builder.Property(c => c.PriceHigh).HasColumnName("price_high").HasPrecision(5, 4);
        builder.Property(c => c.PriceLow).HasColumnName("price_low").HasPrecision(5, 4);
        builder.Property(c => c.PriceClose).HasColumnName("price_close").HasPrecision(5, 4);

        // Yes Ask OHLC
        builder.Property(c => c.YesAskOpen).HasColumnName("yes_ask_open").HasPrecision(5, 4);
        builder.Property(c => c.YesAskHigh).HasColumnName("yes_ask_high").HasPrecision(5, 4);
        builder.Property(c => c.YesAskLow).HasColumnName("yes_ask_low").HasPrecision(5, 4);
        builder.Property(c => c.YesAskClose).HasColumnName("yes_ask_close").HasPrecision(5, 4);

        // Yes Bid OHLC
        builder.Property(c => c.YesBidOpen).HasColumnName("yes_bid_open").HasPrecision(5, 4);
        builder.Property(c => c.YesBidHigh).HasColumnName("yes_bid_high").HasPrecision(5, 4);
        builder.Property(c => c.YesBidLow).HasColumnName("yes_bid_low").HasPrecision(5, 4);
        builder.Property(c => c.YesBidClose).HasColumnName("yes_bid_close").HasPrecision(5, 4);

        builder.Property(c => c.Volume).HasColumnName("volume");
        builder.Property(c => c.OpenInterest).HasColumnName("open_interest");
        builder.Property(c => c.DataRegime).HasColumnName("data_regime").HasConversion<string>();
        builder.Property(c => c.TimeToExpirySec).HasColumnName("time_to_expiry_sec");

        builder.HasIndex(c => new { c.MarketId, c.PeriodEnd, c.IntervalMinutes })
            .IsUnique()
            .HasDatabaseName("idx_candlesticks_unique");

        builder.HasIndex(c => c.MarketId).HasDatabaseName("idx_candlesticks_market");

        builder.HasOne(c => c.Market).WithMany(m => m.Candlesticks).HasForeignKey(c => c.MarketId);
    }
}
