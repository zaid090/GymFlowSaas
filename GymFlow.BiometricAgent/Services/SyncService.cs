using System.Net.Http.Json;
using GymFlow.BiometricAgent.Config;
using GymFlow.BiometricAgent.Models;
using Microsoft.Extensions.Options;

namespace GymFlow.BiometricAgent.Services;

public class SyncService
{
    private readonly ILogger<SyncService> _logger;
    private readonly DeviceService _deviceService;
    private readonly RetryQueueService _retryQueueService;
    private readonly HttpClient _httpClient;
    private readonly AppSettings _settings;

    public SyncService(
        ILogger<SyncService> logger,
        DeviceService deviceService,
        RetryQueueService retryQueueService,
        IHttpClientFactory httpClientFactory,
        IOptions<AppSettings> settings)
    {
        _logger = logger;
        _deviceService = deviceService;
        _retryQueueService = retryQueueService;
        _httpClient = httpClientFactory.CreateClient("GymFlowApi");
        _settings = settings.Value;
    }

    public async Task RunCycleAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _retryQueueService.RetryPendingAsync(SendRecordAsync, cancellationToken);

            var connected = await _deviceService.EnsureConnected(cancellationToken);
            if (!connected)
            {
                _logger.LogWarning("Skipping cycle because device is not connected.");
                return;
            }

            var records = await _deviceService.GetAttendanceLogs(cancellationToken);
            if (records.Count == 0)
            {
                _logger.LogInformation("No attendance records retrieved in this cycle.");
                return;
            }

            var sentCount = 0;
            var duplicateCount = 0;
            var queuedCount = 0;

            foreach (var record in records.OrderBy(x => x.PunchTime))
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (string.IsNullOrWhiteSpace(record.DeviceUserId))
                {
                    continue;
                }

                if (await _retryQueueService.IsProcessedAsync(record, cancellationToken))
                {
                    duplicateCount++;
                    continue;
                }

                var sent = await SendRecordAsync(record, cancellationToken);
                if (sent)
                {
                    sentCount++;
                    await _retryQueueService.MarkProcessedAsync(record, cancellationToken);
                    continue;
                }

                queuedCount++;
                await _retryQueueService.EnqueueFailedAsync(record, cancellationToken);
            }

            _logger.LogInformation(
                "Sync cycle complete. Pulled: {Pulled}, Sent: {Sent}, Duplicates: {Duplicates}, Queued: {Queued}",
                records.Count,
                sentCount,
                duplicateCount,
                queuedCount);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("Sync cycle canceled.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sync cycle failed unexpectedly. The next cycle will continue.");
        }
    }

    private async Task<bool> SendRecordAsync(AttendanceRecord record, CancellationToken cancellationToken)
    {
        var payload = new
        {
            tenantId = _settings.Tenant.TenantId,
            deviceId = _settings.Tenant.DeviceId,
            deviceUserId = record.DeviceUserId,
            punchTime = record.PunchTime
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "api/biometric/attendance")
        {
            Content = JsonContent.Create(payload)
        };

        request.Headers.Add("X-Api-Key", _settings.Api.ApiKey);

        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                _logger.LogDebug("Sent attendance. DeviceUserId: {DeviceUserId}, PunchTime: {PunchTime}", record.DeviceUserId, record.PunchTime);
                return true;
            }

            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning(
                "Attendance API call failed. Status: {StatusCode}, DeviceUserId: {DeviceUserId}, Response: {Response}",
                (int)response.StatusCode,
                record.DeviceUserId,
                body);
            return false;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Attendance API call threw exception. DeviceUserId: {DeviceUserId}", record.DeviceUserId);
            return false;
        }
    }
}