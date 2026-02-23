using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SportsOptions.Pipeline;

public class LivePollingWorker : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly PipelineOptions _options;
    private readonly ILogger<LivePollingWorker> _logger;

    public LivePollingWorker(
        IServiceProvider services,
        IOptions<PipelineOptions> options,
        ILogger<LivePollingWorker> logger)
    {
        _services = services;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.EnableLivePolling)
        {
            _logger.LogInformation("Live polling is disabled");
            return;
        }

        _logger.LogInformation("LivePollingWorker starting (tick={TickSec}s, maxPolls={MaxPolls})",
            _options.LivePollTickIntervalSec, _options.MaxPollsPerTick);

        var tickInterval = TimeSpan.FromSeconds(_options.LivePollTickIntervalSec);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var poller = scope.ServiceProvider.GetRequiredService<LiveMarketPoller>();
                await poller.PollDueMarketsAsync(_options.MaxPollsPerTick, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Live polling tick failed");
            }

            await Task.Delay(tickInterval, stoppingToken);
        }

        _logger.LogInformation("LivePollingWorker finished");
    }
}
