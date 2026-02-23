using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class PlayerConfiguration : IEntityTypeConfiguration<Player>
{
    public void Configure(EntityTypeBuilder<Player> builder)
    {
        builder.ToTable("players");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.SportId).HasColumnName("sport_id");
        builder.Property(p => p.TeamId).HasColumnName("team_id");
        builder.Property(p => p.Name).HasColumnName("name").IsRequired();
        builder.Property(p => p.Position).HasColumnName("position");
        builder.Property(p => p.ExternalIds).HasColumnName("external_ids").HasColumnType("jsonb").HasDefaultValueSql("'{}'");
        builder.Property(p => p.Active).HasColumnName("active").HasDefaultValue(true);
        builder.Property(p => p.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder.HasIndex(p => p.SportId).HasDatabaseName("idx_players_sport");
        builder.HasIndex(p => p.TeamId).HasDatabaseName("idx_players_team");

        builder.HasOne(p => p.Sport).WithMany(s => s.Players).HasForeignKey(p => p.SportId);
        builder.HasOne(p => p.Team).WithMany(t => t.Players).HasForeignKey(p => p.TeamId);
    }
}
