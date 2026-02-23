using Microsoft.EntityFrameworkCore;
using SportsOptions.Domain.Entities;
using SportsOptions.Domain.Enums;

namespace SportsOptions.Infrastructure;

public class SportsOptionsDbContext : DbContext
{
    public SportsOptionsDbContext(DbContextOptions<SportsOptionsDbContext> options) : base(options) { }

    public DbSet<Sport> Sports => Set<Sport>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Market> Markets => Set<Market>();
    public DbSet<MarketSnapshot> MarketSnapshots => Set<MarketSnapshot>();
    public DbSet<Candlestick> Candlesticks => Set<Candlestick>();
    public DbSet<Trade> Trades => Set<Trade>();
    public DbSet<OrderbookSnapshot> OrderbookSnapshots => Set<OrderbookSnapshot>();
    public DbSet<InformationEvent> InformationEvents => Set<InformationEvent>();
    public DbSet<CollectionConfig> CollectionConfigs => Set<CollectionConfig>();
    public DbSet<ProbabilityPath> ProbabilityPaths => Set<ProbabilityPath>();
    public DbSet<ModelFit> ModelFits => Set<ModelFit>();
    public DbSet<JumpDetection> JumpDetections => Set<JumpDetection>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SportsOptionsDbContext).Assembly);

        // Collection config seed data is inserted by BackfillOrchestrator.SeedSportsAsync
        // to avoid PendingModelChangesWarning from dynamic DateTimeOffset defaults.
    }
}
