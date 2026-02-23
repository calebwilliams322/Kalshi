using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SportsOptions.Pipeline;

public class HistoricalBackfillWorker : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<HistoricalBackfillWorker> _logger;
    private readonly BackfillOptions _options;

    public HistoricalBackfillWorker(
        IServiceProvider services,
        IOptions<BackfillOptions> options,
        ILogger<HistoricalBackfillWorker> logger)
    {
        _services = services;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("HistoricalBackfillWorker starting");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var orchestrator = scope.ServiceProvider.GetRequiredService<BackfillOrchestrator>();
                await orchestrator.RunAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Backfill cancelled");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Backfill cycle failed, will retry next cycle");
            }

            if (_options.BackfillIntervalHours <= 0)
            {
                _logger.LogInformation("BackfillIntervalHours=0, exiting after single run");
                break;
            }

            var delay = TimeSpan.FromHours(_options.BackfillIntervalHours);
            _logger.LogInformation("Next backfill in {Hours:F1}h", _options.BackfillIntervalHours);
            await Task.Delay(delay, stoppingToken);
        }

        _logger.LogInformation("HistoricalBackfillWorker finished");
    }
}
