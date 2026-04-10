using System.Text.Json;
using GymFlow.BiometricAgent.Config;
using GymFlow.BiometricAgent.Models;
using Microsoft.Extensions.Options;

namespace GymFlow.BiometricAgent.Services;

public class RetryQueueService
{
    private readonly ILogger<RetryQueueService> _logger;
    private readonly AppSettings _settings;
    private readonly SemaphoreSlim _mutex = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly List<AttendanceRecord> _retryQueue = new();
    private readonly HashSet<string> _processedFingerprints = new(StringComparer.Ordinal);
    private readonly Queue<string> _processedOrder = new();
    private string _queueFilePath = string.Empty;
    private string _fingerprintsFilePath = string.Empty;
    private bool _initialized;

    public RetryQueueService(ILogger<RetryQueueService> logger, IOptions<AppSettings> settings)
    {
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            if (_initialized)
            {
                return;
            }

            var dataDir = Path.GetFullPath(_settings.Storage.DataDirectory);
            Directory.CreateDirectory(dataDir);

            _queueFilePath = Path.Combine(dataDir, _settings.Storage.RetryQueueFile);
            _fingerprintsFilePath = Path.Combine(dataDir, _settings.Storage.ProcessedFingerprintsFile);

            if (File.Exists(_queueFilePath))
            {
                var queueJson = await File.ReadAllTextAsync(_queueFilePath, cancellationToken);
                if (!string.IsNullOrWhiteSpace(queueJson))
                {
                    var queueItems = JsonSerializer.Deserialize<List<AttendanceRecord>>(queueJson, _jsonOptions) ?? new List<AttendanceRecord>();
                    _retryQueue.AddRange(queueItems);
                }
            }

            if (File.Exists(_fingerprintsFilePath))
            {
                var lines = await File.ReadAllLinesAsync(_fingerprintsFilePath, cancellationToken);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    if (_processedFingerprints.Add(line))
                    {
                        _processedOrder.Enqueue(line);
                    }
                }
            }

            TrimProcessedCacheIfNeeded();
            _initialized = true;
            _logger.LogInformation("Retry queue initialized. Pending: {PendingCount}, Processed fingerprints: {ProcessedCount}", _retryQueue.Count, _processedFingerprints.Count);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<bool> IsProcessedAsync(AttendanceRecord record, CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken);
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            return _processedFingerprints.Contains(GetFingerprint(record));
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task MarkProcessedAsync(AttendanceRecord record, CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken);
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            var fingerprint = GetFingerprint(record);
            if (_processedFingerprints.Add(fingerprint))
            {
                _processedOrder.Enqueue(fingerprint);
                TrimProcessedCacheIfNeeded();
                await PersistFingerprintsAsync(cancellationToken);
            }
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task EnqueueFailedAsync(AttendanceRecord record, CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken);
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            var fingerprint = GetFingerprint(record);
            var exists = _retryQueue.Any(x => GetFingerprint(x) == fingerprint);
            if (!exists)
            {
                _retryQueue.Add(record);
                await PersistQueueAsync(cancellationToken);
                _logger.LogWarning("Queued failed log for retry. DeviceUserId: {DeviceUserId}, PunchTime: {PunchTime}", record.DeviceUserId, record.PunchTime);
            }
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<int> RetryPendingAsync(
        Func<AttendanceRecord, CancellationToken, Task<bool>> sendFunc,
        CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken);

        List<AttendanceRecord> snapshot;
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            snapshot = _retryQueue
                .OrderBy(x => x.PunchTime)
                .ToList();
        }
        finally
        {
            _mutex.Release();
        }

        if (snapshot.Count == 0)
        {
            return 0;
        }

        var successCount = 0;

        foreach (var item in snapshot)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            var sent = false;
            try
            {
                sent = await sendFunc(item, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Retry send raised an exception. Item will remain queued.");
            }

            if (!sent)
            {
                continue;
            }

            await _mutex.WaitAsync(cancellationToken);
            try
            {
                var fingerprint = GetFingerprint(item);
                _retryQueue.RemoveAll(x => GetFingerprint(x) == fingerprint);

                if (_processedFingerprints.Add(fingerprint))
                {
                    _processedOrder.Enqueue(fingerprint);
                }

                TrimProcessedCacheIfNeeded();
                await PersistQueueAsync(cancellationToken);
                await PersistFingerprintsAsync(cancellationToken);
                successCount++;
            }
            finally
            {
                _mutex.Release();
            }
        }

        if (successCount > 0)
        {
            _logger.LogInformation("Retried and sent {Count} queued attendance record(s).", successCount);
        }

        return successCount;
    }

    private async Task EnsureInitializedAsync(CancellationToken cancellationToken)
    {
        if (_initialized)
        {
            return;
        }

        await InitializeAsync(cancellationToken);
    }

    private async Task PersistQueueAsync(CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(_retryQueue, _jsonOptions);
        await File.WriteAllTextAsync(_queueFilePath, json, cancellationToken);
    }

    private async Task PersistFingerprintsAsync(CancellationToken cancellationToken)
    {
        await File.WriteAllLinesAsync(_fingerprintsFilePath, _processedOrder, cancellationToken);
    }

    private string GetFingerprint(AttendanceRecord record)
    {
        var user = record.DeviceUserId.Trim().ToLowerInvariant();
        var utcPunch = record.PunchTime.Kind == DateTimeKind.Utc
            ? record.PunchTime
            : record.PunchTime.ToUniversalTime();
        return $"{user}|{utcPunch:O}";
    }

    private void TrimProcessedCacheIfNeeded()
    {
        while (_processedOrder.Count > _settings.Storage.MaxProcessedFingerprints)
        {
            var oldest = _processedOrder.Dequeue();
            _processedFingerprints.Remove(oldest);
        }
    }
}