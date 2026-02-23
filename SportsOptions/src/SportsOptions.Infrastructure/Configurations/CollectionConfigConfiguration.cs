using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class CollectionConfigConfiguration : IEntityTypeConfiguration<CollectionConfig>
{
    public void Configure(EntityTypeBuilder<CollectionConfig> builder)
    {
        builder.ToTable("collection_configs");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.DataRegime).HasColumnName("data_regime").HasConversion<string>().IsRequired();
        builder.Property(c => c.PollIntervalSec).HasColumnName("poll_interval_sec").IsRequired();
        builder.Property(c => c.Description).HasColumnName("description");
        builder.Property(c => c.Active).HasColumnName("active").HasDefaultValue(true);
        builder.Property(c => c.StartOffsetSec).HasColumnName("start_offset_sec");
        builder.Property(c => c.StopOffsetSec).HasColumnName("stop_offset_sec");
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

        builder.HasIndex(c => c.DataRegime).IsUnique();
    }
}
