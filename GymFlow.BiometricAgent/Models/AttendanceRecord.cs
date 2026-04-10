namespace GymFlow.BiometricAgent.Models;

public sealed class AttendanceRecord
{
    public string DeviceUserId { get; set; } = string.Empty;
    public DateTime PunchTime { get; set; }
}