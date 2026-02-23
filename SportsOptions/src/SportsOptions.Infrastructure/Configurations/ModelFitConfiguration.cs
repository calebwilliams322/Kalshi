using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportsOptions.Domain.Entities;

namespace SportsOptions.Infrastructure.Configurations;

public class ModelFitConfiguration : IEntityTypeConfiguration<ModelFit>
{
    public void Configure(EntityTypeBuilder<ModelFit> builder)
    {
        builder.ToTable("model_fits");

        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).HasColumnName("id");
        builder.Property(f => f.MarketId).HasColumnName("market_id");
        builder.Property(f => f.ModelName).HasColumnName("model_name").IsRequired();
        builder.Property(f => f.ModelVersion).HasColumnName("model_version");
        builder.Property(f => f.Parameters).HasColumnName("parameters").HasColumnType("jsonb").IsRequired();
        builder.Property(f => f.LogLikelihood).HasColumnName("log_likelihood").HasPrecision(12, 4);
        builder.Property(f => f.Aic).HasColumnName("aic").HasPrecision(12, 4);
        builder.Property(f => f.Bic).HasColumnName("bic").HasPrecision(12, 4);
        builder.Property(f => f.NObservations).HasColumnName("n_observations");
        builder.Property(f => f.ResidualStats).HasColumnName("residual_stats").HasColumnType("jsonb");
        builder.Property(f => f.FitStart).HasColumnName("fit_start");
        builder.Property(f => f.FitEnd).HasColumnName("fit_end");
        builder.Property(f => f.DataRegime).HasColumnName("data_regime").HasConversion<string>();
        builder.Property(f => f.SportCode).HasColumnName("sport_code").HasConversion<string>();
        builder.Property(f => f.MarketTypeFilter).HasColumnName("market_type_filter").HasConversion<string>();
        builder.Property(f => f.Notes).HasColumnName("notes");
        builder.Property(f => f.Metadata).HasColumnName("metadata").HasColumnType("jsonb").HasDefaultValueSql("'{}'");
        builder.Property(f => f.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

        builder.HasIndex(f => f.MarketId).HasDatabaseName("idx_model_fits_market");
        builder.HasIndex(f => f.ModelName).HasDatabaseName("idx_model_fits_model");

        builder.HasOne(f => f.Market).WithMany().HasForeignKey(f => f.MarketId);
    }
}
