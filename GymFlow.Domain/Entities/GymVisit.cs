using GymFlow.Domain.Common;

namespace GymFlow.Domain.Entities;

public class GymVisit : BaseEntity
{
    public Guid ClientId { get; set; }
    public DateTime VisitTimeUtc { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public Guid SourceAttendanceLogId { get; set; }

    public Tenant? Tenant { get; set; }
    public Client? Client { get; set; }
    public AttendanceLog? SourceAttendanceLog { get; set; }
}
