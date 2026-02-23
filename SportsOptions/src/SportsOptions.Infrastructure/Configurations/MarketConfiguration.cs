using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;
using SportsOptions.Domain.Enums;

namespace SportsOptions.Infrastructure.Configurations;

public class MarketConfiguration : IEntityTypeConfiguration<Market>
{
    public void Configure(EntityTypeBuilder<Market> builder)
    {
        builder.ToTable("markets");

        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.EventId).HasColumnName("event_id");
        builder.Property(m => m.KalshiTicker).HasColumnName("kalshi_ticker");
        builder.Property(m => m.KalshiMarketId).HasColumnName("kalshi_market_id");
        builder.Property(m => m.MarketType).HasColumnName("market_type").HasConversion<string>().IsRequired();
        builder.Property(m => m.Title).HasColumnName("title").IsRequired();
        builder.Property(m => m.Subtitle).HasColumnName("subtitle");
        builder.Property(m => m.Threshold).HasColumnName("threshold").HasPrecision(10, 2);
        builder.Property(m => m.ThresholdUnit).HasColumnName("threshold_unit");
        builder.Property(m => m.PlayerId).HasColumnName("player_id");
        builder.Property(m => m.StatType).HasColumnName("stat_type");
        builder.Property(m => m.TeamId).HasColumnName("team_id");
        builder.Property(m => m.YesAsk).HasColumnName("yes_ask").HasPrecision(5, 4);
        builder.Property(m => m.YesBid).HasColumnName("yes_bid").HasPrecision(5, 4);
        builder.Property(m => m.NoAsk).HasColumnName("no_ask").HasPrecision(5, 4);
        builder.Property(m => m.NoBid).HasColumnName("no_bid").HasPrecision(5, 4);
        builder.Property(m => m.LastPrice).HasColumnName("last_price").HasPrecision(5, 4);
        builder.Property(m => m.Volume).HasColumnName("volume").HasDefaultValue(0);
        builder.Property(m => m.OpenInterest).HasColumnName("open_interest").HasDefaultValue(0);
        builder.Property(m => m.Status).HasColumnName("status").HasConversion<string>().HasDefaultValue(MarketStatus.NotYetOpen);
        builder.Property(m => m.SettledAt).HasColumnName("settled_at");
        builder.Property(m => m.SettlementValue).HasColumnName("settlement_value");
        builder.Property(m => m.OpenTime).HasColumnName("open_time");
        builder.Property(m => m.CloseTime).HasColumnName("close_time");
        builder.Property(m => m.ExpirationTime).HasColumnName("expiration_time");
        builder.Property(m => m.CandlesticksBackfilled).HasColumnName("candlesticks_backfilled").HasDefaultValue(false);
        builder.Property(m => m.LastPolledAt).HasColumnName("last_polled_at");
        builder.Property(m => m.ProbabilityPathsBuilt).HasColumnName("probability_paths_built").HasDefaultValue(false);
        builder.Property(m => m.Metadata).HasColumnName("metadata").HasColumnType("jsonb").HasDefaultValueSql("'{}'");
        builder.Property(m => m.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        builder.Property(m => m.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

        builder.HasIndex(m => m.KalshiTicker).IsUnique();
        builder.HasIndex(m => m.EventId).HasDatabaseName("idx_markets_event");
        builder.HasIndex(m => m.MarketType).HasDatabaseName("idx_markets_type");
        builder.HasIndex(m => m.Status).HasDatabaseName("idx_markets_status");
        builder.HasIndex(m => new { m.Status, m.CandlesticksBackfilled }).HasDatabaseName("idx_markets_backfill_status");
        builder.HasIndex(m => m.PlayerId).HasDatabaseName("idx_markets_player");
        builder.HasIndex(m => m.TeamId).HasDatabaseName("idx_markets_team");
        builder.HasIndex(m => m.KalshiTicker).HasDatabaseName("idx_markets_kalshi");

        builder.HasOne(m => m.Event).WithMany(e => e.Markets).HasForeignKey(m => m.EventId);
        builder.HasOne(m => m.Player).WithMany().HasForeignKey(m => m.PlayerId);
        builder.HasOne(m => m.Team).WithMany().HasForeignKey(m => m.TeamId);
    }
}
