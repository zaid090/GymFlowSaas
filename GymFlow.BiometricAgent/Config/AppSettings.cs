using System.ComponentModel.DataAnnotations;

namespace GymFlow.BiometricAgent.Config;

public sealed class AppSettings
{
    [Required]
    public DeviceOptions Device { get; set; } = new();

    [Required]
    public ApiOptions Api { get; set; } = new();

    [Required]
    public TenantOptions Tenant { get; set; } = new();

    [Required]
    public SyncOptions Sync { get; set; } = new();

    [Required]
    public StorageOptions Storage { get; set; } = new();
}

public sealed class DeviceOptions
{
    [Required]
    public string IpAddress { get; set; } = "192.168.1.201";

    [Range(1, 65535)]
    public int Port { get; set; } = 4370;

    [Range(1, 255)]
    public int MachineNumber { get; set; } = 1;
}

public sealed class ApiOptions
{
    [Required]
    public string BaseUrl { get; set; } = "https://your-api.com";

    [Required]
    public string ApiKey { get; set; } = "your-secret-key";

    [Range(5, 300)]
    public int TimeoutSeconds { get; set; } = 30;
}

public sealed class TenantOptions
{
    [Required]
    public string TenantId { get; set; } = "gym-123";

    [Required]
    public string DeviceId { get; set; } = "device-1";
}

public sealed class SyncOptions
{
    [Range(30, 60)]
    public int PollIntervalSeconds { get; set; } = 30;
}

public sealed class StorageOptions
{
    [Required]
    public string DataDirectory { get; set; } = "data";

    [Required]
    public string RetryQueueFile { get; set; } = "retry-queue.json";

    [Required]
    public string ProcessedFingerprintsFile { get; set; } = "processed-fingerprints.txt";

    [Range(1000, 200000)]
    public int MaxProcessedFingerprints { get; set; } = 50000;
}