using GymFlow.BiometricAgent.Config;
using GymFlow.BiometricAgent.Models;
using Microsoft.Extensions.Options;

namespace GymFlow.BiometricAgent.Services;

public class DeviceService
{
    private readonly ILogger<DeviceService> _logger;
    private readonly AppSettings _settings;
    private readonly SemaphoreSlim _mutex = new(1, 1);
    private dynamic? _zkem;
    private bool _isConnected;

    public DeviceService(ILogger<DeviceService> logger, IOptions<AppSettings> settings)
    {
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task<bool> Connect(string ip, int port, CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            if (_isConnected)
            {
                return true;
            }

            return await Task.Run(() =>
            {
                try
                {
                    if (!OperatingSystem.IsWindows())
                    {
                        _logger.LogError("zkemkeeper COM integration is only supported on Windows hosts.");
                        return false;
                    }

                    var comType = Type.GetTypeFromProgID("zkemkeeper.CZKEM");
                    if (comType is null)
                    {
                        _logger.LogError("Unable to create zkemkeeper COM object. Ensure zkemkeeper.dll is installed and registered.");
                        return false;
                    }

                    _zkem = Activator.CreateInstance(comType);
                    if (_zkem is null)
                    {
                        _logger.LogError("Failed to instantiate zkemkeeper.CZKEM COM object.");
                        return false;
                    }

                    var connected = (bool)_zkem.Connect_Net(ip, port);
                    if (!connected)
                    {
                        var sdkError = TryGetLastError();
                        _logger.LogWarning("Biometric device connection failed. Device {Ip}:{Port}. SDK error: {SdkError}", ip, port, sdkError);
                        _zkem = null;
                        return false;
                    }

                    _isConnected = true;
                    _logger.LogInformation("Connected to biometric device at {Ip}:{Port}.", ip, port);
                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error while connecting to biometric device at {Ip}:{Port}", ip, port);
                    _zkem = null;
                    _isConnected = false;
                    return false;
                }
            }, cancellationToken);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task Disconnect(CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            await Task.Run(() =>
            {
                try
                {
                    if (_zkem is not null)
                    {
                        _zkem.Disconnect();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Device disconnect raised an error.");
                }
                finally
                {
                    _zkem = null;
                    _isConnected = false;
                }
            }, cancellationToken);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<IReadOnlyList<AttendanceRecord>> GetAttendanceLogs(CancellationToken cancellationToken = default)
    {
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            if (!_isConnected || _zkem is null)
            {
                _logger.LogWarning("Device log pull skipped: device is not connected.");
                return Array.Empty<AttendanceRecord>();
            }

            return await Task.Run<IReadOnlyList<AttendanceRecord>>(() =>
            {
                var logs = new List<AttendanceRecord>();

                try
                {
                    var machineNumber = _settings.Device.MachineNumber;
                    var readOk = (bool)_zkem.ReadGeneralLogData(machineNumber);
                    if (!readOk)
                    {
                        var sdkError = TryGetLastError();
                        _logger.LogWarning("ReadGeneralLogData failed for machine {MachineNumber}. SDK error: {SdkError}", machineNumber, sdkError);
                        return logs;
                    }

                    while (true)
                    {
                        var enrollNumber = string.Empty;
                        var verifyMode = 0;
                        var inOutMode = 0;
                        var year = 0;
                        var month = 0;
                        var day = 0;
                        var hour = 0;
                        var minute = 0;
                        var second = 0;
                        var workCode = 0;

                        var hasLog = (bool)_zkem.SSR_GetGeneralLogData(
                            machineNumber,
                            out enrollNumber,
                            out verifyMode,
                            out inOutMode,
                            out year,
                            out month,
                            out day,
                            out hour,
                            out minute,
                            out second,
                            ref workCode);

                        if (!hasLog)
                        {
                            break;
                        }

                        if (string.IsNullOrWhiteSpace(enrollNumber))
                        {
                            continue;
                        }

                        DateTime punchTime;
                        try
                        {
                            punchTime = new DateTime(year, month, day, hour, minute, second, DateTimeKind.Local).ToUniversalTime();
                        }
                        catch
                        {
                            continue;
                        }

                        logs.Add(new AttendanceRecord
                        {
                            DeviceUserId = enrollNumber.Trim(),
                            PunchTime = punchTime
                        });
                    }

                    _logger.LogInformation("Pulled {Count} attendance records from device.", logs.Count);
                    return logs;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while pulling logs from biometric device. Device state will be reset.");
                    _zkem = null;
                    _isConnected = false;
                    return logs;
                }
            }, cancellationToken);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<bool> EnsureConnected(CancellationToken cancellationToken = default)
    {
        return await Connect(_settings.Device.IpAddress, _settings.Device.Port, cancellationToken);
    }

    private int TryGetLastError()
    {
        try
        {
            if (_zkem is null)
            {
                return -1;
            }

            var code = 0;
            _zkem.GetLastError(ref code);
            return code;
        }
        catch
        {
            return -1;
        }
    }
}