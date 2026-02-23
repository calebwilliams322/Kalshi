using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class ProbabilityPathConfiguration : IEntityTypeConfiguration<ProbabilityPath>
{
    public void Configure(EntityTypeBuilder<ProbabilityPath> builder)
    {
        builder.ToTable("probability_paths");

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").UseIdentityAlwaysColumn();
        builder.Property(p => p.MarketId).HasColumnName("market_id");
        builder.Property(p => p.T).HasColumnName("t").IsRequired();
        builder.Property(p => p.Tau).HasColumnName("tau").HasPrecision(12, 6);
        builder.Property(p => p.TauFraction).HasColumnName("tau_fraction").HasPrecision(8, 6);
        builder.Property(p => p.P).HasColumnName("p").HasPrecision(5, 4).IsRequired();
        builder.Property(p => p.LogitP).HasColumnName("logit_p").HasPrecision(8, 4);
        builder.Property(p => p.LogOdds).HasColumnName("log_odds").HasPrecision(8, 4);
        builder.Property(p => p.Dp).HasColumnName("dp").HasPrecision(6, 4);
        builder.Property(p => p.DpSquared).HasColumnName("dp_squared").HasPrecision(8, 6);
        builder.Property(p => p.DLogit).HasColumnName("d_logit").HasPrecision(8, 4);
        builder.Property(p => p.RealizedVol20).HasColumnName("realized_vol_20").HasPrecision(8, 6);
        builder.Property(p => p.RealizedVol50).HasColumnName("realized_vol_50").HasPrecision(8, 6);
        builder.Property(p => p.DataRegime).HasColumnName("data_regime").HasConversion<string>();
        builder.Property(p => p.ResampleInterval).HasColumnName("resample_interval");

        builder.HasIndex(p => new { p.MarketId, p.T, p.ResampleInterval }).IsUnique();
        builder.HasIndex(p => new { p.MarketId, p.T }).HasDatabaseName("idx_paths_market");

        builder.HasOne(p => p.Market).WithMany().HasForeignKey(p => p.MarketId);
    }
}
