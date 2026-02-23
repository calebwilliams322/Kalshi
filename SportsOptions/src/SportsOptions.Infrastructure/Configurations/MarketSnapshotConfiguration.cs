using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class MarketSnapshotConfiguration : IEntityTypeConfiguration<MarketSnapshot>
{
    public void Configure(EntityTypeBuilder<MarketSnapshot> builder)
    {
        builder.ToTable("market_snapshots");

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(s => s.MarketId).HasColumnName("market_id");
        builder.Property(s => s.CapturedAt).HasColumnName("captured_at").IsRequired();
        builder.Property(s => s.YesAsk).HasColumnName("yes_ask").HasPrecision(5, 4);
        builder.Property(s => s.YesBid).HasColumnName("yes_bid").HasPrecision(5, 4);
        builder.Property(s => s.NoAsk).HasColumnName("no_ask").HasPrecision(5, 4);
        builder.Property(s => s.NoBid).HasColumnName("no_bid").HasPrecision(5, 4);
        builder.Property(s => s.MidPrice).HasColumnName("mid_price").HasPrecision(5, 4);
        builder.Property(s => s.Spread).HasColumnName("spread").HasPrecision(5, 4);
        builder.Property(s => s.Volume).HasColumnName("volume");
        builder.Property(s => s.VolumeDelta).HasColumnName("volume_delta");
        builder.Property(s => s.OpenInterest).HasColumnName("open_interest");
        builder.Property(s => s.DataRegime).HasColumnName("data_regime").HasConversion<string>();
        builder.Property(s => s.LogitMid).HasColumnName("logit_mid").HasPrecision(8, 4);
        builder.Property(s => s.TimeToExpirySec).HasColumnName("time_to_expiry_sec");
        builder.Property(s => s.Metadata).HasColumnName("metadata").HasColumnType("jsonb").HasDefaultValueSql("'{}'");

        builder.HasIndex(s => new { s.MarketId, s.CapturedAt }).HasDatabaseName("idx_snapshots_market_time");
        builder.HasIndex(s => s.CapturedAt).HasDatabaseName("idx_snapshots_time");
        builder.HasIndex(s => new { s.MarketId, s.CapturedAt }).IsUnique().HasDatabaseName("idx_snapshots_unique");

        builder.HasOne(s => s.Market).WithMany(m => m.Snapshots).HasForeignKey(s => s.MarketId);
    }
}
