using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class JumpDetectionConfiguration : IEntityTypeConfiguration<JumpDetection>
{
    public void Configure(EntityTypeBuilder<JumpDetection> builder)
    {
        builder.ToTable("jump_detections");

        builder.HasKey(j => j.Id);
        builder.Property(j => j.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(j => j.MarketId).HasColumnName("market_id");
        builder.Property(j => j.DetectedAt).HasColumnName("detected_at").IsRequired();
        builder.Property(j => j.JumpSize).HasColumnName("jump_size").HasPrecision(6, 4).IsRequired();
        builder.Property(j => j.PreJumpPrice).HasColumnName("pre_jump_price").HasPrecision(5, 4);
        builder.Property(j => j.PostJumpPrice).HasColumnName("post_jump_price").HasPrecision(5, 4);
        builder.Property(j => j.LogitJumpSize).HasColumnName("logit_jump_size").HasPrecision(8, 4);
        builder.Property(j => j.Method).HasColumnName("method").IsRequired();
        builder.Property(j => j.TestStatistic).HasColumnName("test_statistic").HasPrecision(8, 4);
        builder.Property(j => j.PValue).HasColumnName("p_value").HasPrecision(8, 6);
        builder.Property(j => j.InfoEventId).HasColumnName("info_event_id");
        builder.Property(j => j.TimeToInfoSec).HasColumnName("time_to_info_sec");
        builder.Property(j => j.Metadata).HasColumnName("metadata").HasColumnType("jsonb").HasDefaultValueSql("'{}'");
        builder.Property(j => j.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder.HasIndex(j => new { j.MarketId, j.DetectedAt }).HasDatabaseName("idx_jumps_market");
        builder.HasIndex(j => j.Method).HasDatabaseName("idx_jumps_method");

        builder.HasOne(j => j.Market).WithMany().HasForeignKey(j => j.MarketId);
        builder.HasOne(j => j.InfoEvent).WithMany().HasForeignKey(j => j.InfoEventId);
    }
}
