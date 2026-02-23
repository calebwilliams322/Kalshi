using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SportsOptions.Pipeline.Etl;

public class ProbabilityPathWorker : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly EtlOptions _options;
    private readonly ILogger<ProbabilityPathWorker> _logger;

    public ProbabilityPathWorker(
        IServiceProvider services,
        IOptions<EtlOptions> options,
        ILogger<ProbabilityPathWorker> logger)
    {
        _services = services;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ProbabilityPathWorker starting (interval={Hours:F1}h)", _options.IntervalHours);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var builder = scope.ServiceProvider.GetRequiredService<ProbabilityPathBuilder>();
                await builder.RunAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ETL cycle failed, will retry next cycle");
            }

            if (_options.IntervalHours <= 0)
            {
                _logger.LogInformation("ETL IntervalHours=0, exiting after single run");
                break;
            }

            var delay = TimeSpan.FromHours(_options.IntervalHours);
            _logger.LogInformation("Next ETL run in {Hours:F1}h", _options.IntervalHours);
            await Task.Delay(delay, stoppingToken);
        }

        _logger.LogInformation("ProbabilityPathWorker finished");
    }
}
