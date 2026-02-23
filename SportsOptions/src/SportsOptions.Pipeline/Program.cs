using Microsoft.EntityFrameworkCore;
using Serilog;
using SportsOptions.Domain.Interfaces;
using SportsOptions.Infrastructure;
using SportsOptions.Infrastructure.Services;
using SportsOptions.KalshiClient;
using SportsOptions.Pipeline;
using SportsOptions.Pipeline.Etl;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("System.Net.Http", Serilog.Events.LogEventLevel.Warning)
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("SportsOptions Pipeline starting");

    var builder = Host.CreateApplicationBuilder(args);
    builder.Services.AddSerilog();

    // Database
    builder.Services.AddDbContext<SportsOptionsDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

    // Kalshi API client
    builder.Services.AddKalshiClient(builder.Configuration);

    // Bulk insert service (uses its own connection to avoid conflicts with EF Core)
    var connString = builder.Configuration.GetConnectionString("DefaultConnection")!;
    builder.Services.AddSingleton<IBulkInsertService>(new NpgsqlBulkInsertService(connString));

    // Market discovery worker
    builder.Services.Configure<DiscoveryOptions>(builder.Configuration.GetSection(DiscoveryOptions.SectionName));
    builder.Services.AddScoped<MarketDiscoveryOrchestrator>();
    builder.Services.AddHostedService<MarketDiscoveryWorker>();

    // Backfill worker
    builder.Services.Configure<BackfillOptions>(builder.Configuration.GetSection(BackfillOptions.SectionName));
    builder.Services.AddScoped<BackfillOrchestrator>();
    builder.Services.AddHostedService<HistoricalBackfillWorker>();

    // Live polling worker
    builder.Services.Configure<PipelineOptions>(builder.Configuration.GetSection(PipelineOptions.SectionName));
    builder.Services.AddScoped<LiveMarketPoller>();
    builder.Services.AddHostedService<LivePollingWorker>();

    // Probability paths ETL worker
    builder.Services.Configure<EtlOptions>(builder.Configuration.GetSection(EtlOptions.SectionName));
    builder.Services.AddScoped<ProbabilityPathBuilder>();
    builder.Services.AddHostedService<ProbabilityPathWorker>();

    var host = builder.Build();

    // Auto-apply migrations on startup
    using (var scope = host.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<SportsOptionsDbContext>();
        Log.Information("Applying database migrations...");
        await db.Database.MigrateAsync();
        Log.Information("Migrations applied successfully");
    }

    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}
