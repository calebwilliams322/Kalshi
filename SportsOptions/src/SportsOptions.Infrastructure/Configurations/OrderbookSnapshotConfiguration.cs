using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class OrderbookSnapshotConfiguration : IEntityTypeConfiguration<OrderbookSnapshot>
{
    public void Configure(EntityTypeBuilder<OrderbookSnapshot> builder)
    {
        builder.ToTable("orderbook_snapshots");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(o => o.MarketId).HasColumnName("market_id");
        builder.Property(o => o.CapturedAt).HasColumnName("captured_at").IsRequired();
        builder.Property(o => o.Bids).HasColumnName("bids").HasColumnType("jsonb").IsRequired();
        builder.Property(o => o.Asks).HasColumnName("asks").HasColumnType("jsonb").IsRequired();
        builder.Property(o => o.BidDepth).HasColumnName("bid_depth");
        builder.Property(o => o.AskDepth).HasColumnName("ask_depth");
        builder.Property(o => o.WeightedMid).HasColumnName("weighted_mid").HasPrecision(5, 4);
        builder.Property(o => o.Metadata).HasColumnName("metadata").HasColumnType("jsonb").HasDefaultValueSql("'{}'");

        builder.HasIndex(o => new { o.MarketId, o.CapturedAt }).HasDatabaseName("idx_orderbook_market_time");

        builder.HasOne(o => o.Market).WithMany(m => m.OrderbookSnapshots).HasForeignKey(o => o.MarketId);
    }
}
