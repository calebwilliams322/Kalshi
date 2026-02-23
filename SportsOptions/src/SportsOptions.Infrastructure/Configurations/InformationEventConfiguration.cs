using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class InformationEventConfiguration : IEntityTypeConfiguration<InformationEvent>
{
    public void Configure(EntityTypeBuilder<InformationEvent> builder)
    {
        builder.ToTable("information_events");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id");
        builder.Property(i => i.EventId).HasColumnName("event_id");
        builder.Property(i => i.OccurredAt).HasColumnName("occurred_at").IsRequired();
        builder.Property(i => i.InfoType).HasColumnName("info_type").IsRequired();
        builder.Property(i => i.Description).HasColumnName("description").IsRequired();
        builder.Property(i => i.Severity).HasColumnName("severity");
        builder.Property(i => i.HomeScore).HasColumnName("home_score");
        builder.Property(i => i.AwayScore).HasColumnName("away_score");
        builder.Property(i => i.GameClock).HasColumnName("game_clock");
        builder.Property(i => i.Period).HasColumnName("period");
        builder.Property(i => i.Source).HasColumnName("source");
        builder.Property(i => i.SourceUrl).HasColumnName("source_url");
        builder.Property(i => i.PlayerId).HasColumnName("player_id");
        builder.Property(i => i.TeamId).HasColumnName("team_id");
        builder.Property(i => i.Metadata).HasColumnName("metadata").HasColumnType("jsonb").HasDefaultValueSql("'{}'");
        builder.Property(i => i.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder.HasIndex(i => i.EventId).HasDatabaseName("idx_info_events_event");
        builder.HasIndex(i => i.OccurredAt).HasDatabaseName("idx_info_events_time");
        builder.HasIndex(i => i.InfoType).HasDatabaseName("idx_info_events_type");
        builder.HasIndex(i => i.PlayerId).HasDatabaseName("idx_info_events_player");

        builder.HasOne(i => i.Event).WithMany(e => e.InformationEvents).HasForeignKey(i => i.EventId);
        builder.HasOne(i => i.Player).WithMany().HasForeignKey(i => i.PlayerId);
        builder.HasOne(i => i.Team).WithMany().HasForeignKey(i => i.TeamId);
    }
}
