using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;
using SportsOptions.Domain.Enums;

namespace SportsOptions.Infrastructure.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("events");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.SportId).HasColumnName("sport_id");
        builder.Property(e => e.KalshiEventTicker).HasColumnName("kalshi_event_ticker");
        builder.Property(e => e.KalshiSeries).HasColumnName("kalshi_series");
        builder.Property(e => e.Title).HasColumnName("title").IsRequired();
        builder.Property(e => e.EventType).HasColumnName("event_type").IsRequired();
        builder.Property(e => e.DataRegime).HasColumnName("data_regime").HasConversion<string>().IsRequired();
        builder.Property(e => e.Season).HasColumnName("season");
        builder.Property(e => e.HomeTeamId).HasColumnName("home_team_id");
        builder.Property(e => e.AwayTeamId).HasColumnName("away_team_id");
        builder.Property(e => e.ScheduledStart).HasColumnName("scheduled_start");
        builder.Property(e => e.ScheduledEnd).HasColumnName("scheduled_end");
        builder.Property(e => e.MarketOpenTime).HasColumnName("market_open_time");
        builder.Property(e => e.MarketCloseTime).HasColumnName("market_close_time");
        builder.Property(e => e.Status).HasColumnName("status").HasConversion<string>().HasDefaultValue(MarketStatus.NotYetOpen);
        builder.Property(e => e.Metadata).HasColumnName("metadata").HasColumnType("jsonb").HasDefaultValueSql("'{}'");
        builder.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

        builder.HasIndex(e => e.KalshiEventTicker).IsUnique();
        builder.HasIndex(e => e.SportId).HasDatabaseName("idx_events_sport");
        builder.HasIndex(e => e.Status).HasDatabaseName("idx_events_status");
        builder.HasIndex(e => e.ScheduledStart).HasDatabaseName("idx_events_scheduled");
        builder.HasIndex(e => e.KalshiEventTicker).HasDatabaseName("idx_events_kalshi");
        builder.HasIndex(e => e.DataRegime).HasDatabaseName("idx_events_regime");

        builder.HasOne(e => e.Sport).WithMany(s => s.Events).HasForeignKey(e => e.SportId);
        builder.HasOne(e => e.HomeTeam).WithMany().HasForeignKey(e => e.HomeTeamId);
        builder.HasOne(e => e.AwayTeam).WithMany().HasForeignKey(e => e.AwayTeamId);
    }
}
