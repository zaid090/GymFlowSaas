using GymFlow.BiometricAgent.Config;
using GymFlow.BiometricAgent.Services;
using Microsoft.Extensions.Options;

namespace GymFlow.BiometricAgent;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly SyncService _syncService;
    private readonly RetryQueueService _retryQueueService;
    private readonly DeviceService _deviceService;
    private readonly AppSettings _settings;

    public Worker(
        ILogger<Worker> logger,
        SyncService syncService,
        RetryQueueService retryQueueService,
        DeviceService deviceService,
        IOptions<AppSettings> settings)
    {
        _logger = logger;
        _syncService = syncService;
        _retryQueueService = retryQueueService;
        _deviceService = deviceService;
        _settings = settings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("GymFlow.BiometricAgent starting.");

        await _retryQueueService.InitializeAsync(stoppingToken);

        var intervalSeconds = Math.Clamp(_settings.Sync.PollIntervalSeconds, 30, 60);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(intervalSeconds));

        try
        {
            await _syncService.RunCycleAsync(stoppingToken);

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await _syncService.RunCycleAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("GymFlow.BiometricAgent stopping by cancellation request.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error in worker loop. Service will continue running.");
        }
        finally
        {
            try
            {
                await _deviceService.Disconnect();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Device disconnect during shutdown failed.");
            }
        }
    }
}
