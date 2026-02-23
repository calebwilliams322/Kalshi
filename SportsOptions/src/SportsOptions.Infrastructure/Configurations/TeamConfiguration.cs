using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ToTable("teams");

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.SportId).HasColumnName("sport_id");
        builder.Property(t => t.Name).HasColumnName("name").IsRequired();
        builder.Property(t => t.Abbreviation).HasColumnName("abbreviation").IsRequired();
        builder.Property(t => t.City).HasColumnName("city");
        builder.Property(t => t.ExternalIds).HasColumnName("external_ids").HasColumnType("jsonb").HasDefaultValueSql("'{}'");
        builder.Property(t => t.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder.HasIndex(t => new { t.SportId, t.Abbreviation }).IsUnique();

        builder.HasOne(t => t.Sport).WithMany(s => s.Teams).HasForeignKey(t => t.SportId);
    }
}
