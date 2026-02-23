using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SportsOptions.Pipeline;

public class MarketDiscoveryWorker : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly DiscoveryOptions _options;
    private readonly ILogger<MarketDiscoveryWorker> _logger;

    public MarketDiscoveryWorker(
        IServiceProvider services,
        IOptions<DiscoveryOptions> options,
        ILogger<MarketDiscoveryWorker> logger)
    {
        _services = services;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("MarketDiscoveryWorker starting (interval={IntervalMin}min)", _options.IntervalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var orchestrator = scope.ServiceProvider.GetRequiredService<MarketDiscoveryOrchestrator>();
                await orchestrator.RunAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Discovery cancelled");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Discovery cycle failed, will retry next cycle");
            }

            var delay = TimeSpan.FromMinutes(_options.IntervalMinutes);
            _logger.LogInformation("Next discovery in {Minutes:F0}min", _options.IntervalMinutes);
            await Task.Delay(delay, stoppingToken);
        }

        _logger.LogInformation("MarketDiscoveryWorker finished");
    }
}
