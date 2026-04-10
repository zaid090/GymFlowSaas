using System.ComponentModel.DataAnnotations;

namespace GymFlow.Application.DTOs.Attendance;

public class AttendanceIngestRequestDto
{
    [Required]
    public Guid TenantId { get; set; }

    [Required]
    [MaxLength(100)]
    public string DeviceUserId { get; set; } = string.Empty;

    [Required]
    public DateTime PunchTime { get; set; }

    [Required]
    [MaxLength(100)]
    public string DeviceId { get; set; } = string.Empty;
}

public class AttendanceIngestResultDto
{
    public Guid AttendanceLogId { get; set; }
    public bool VisitCreated { get; set; }
    public bool IgnoredAsDuplicate { get; set; }
    public Guid? VisitId { get; set; }
    public string Message { get; set; } = string.Empty;
}
