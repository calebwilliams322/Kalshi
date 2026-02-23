using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class TradeConfiguration : IEntityTypeConfiguration<Trade>
{
    public void Configure(EntityTypeBuilder<Trade> builder)
    {
        builder.ToTable("trades");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(t => t.MarketId).HasColumnName("market_id");
        builder.Property(t => t.KalshiTradeId).HasColumnName("kalshi_trade_id");
        builder.Property(t => t.TradedAt).HasColumnName("traded_at").IsRequired();
        builder.Property(t => t.Price).HasColumnName("price").HasPrecision(5, 4).IsRequired();
        builder.Property(t => t.Count).HasColumnName("count").HasDefaultValue(1);
        builder.Property(t => t.Side).HasColumnName("side");
        builder.Property(t => t.TakerSide).HasColumnName("taker_side");
        builder.Property(t => t.Metadata).HasColumnName("metadata").HasColumnType("jsonb").HasDefaultValueSql("'{}'");

        builder.HasIndex(t => new { t.MarketId, t.TradedAt }).HasDatabaseName("idx_trades_market_time");
        builder.HasIndex(t => t.TradedAt).HasDatabaseName("idx_trades_time");

        builder.HasOne(t => t.Market).WithMany(m => m.Trades).HasForeignKey(t => t.MarketId);
    }
}
