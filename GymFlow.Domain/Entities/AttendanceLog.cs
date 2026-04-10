using GymFlow.Domain.Common;

namespace GymFlow.Domain.Entities;

public class AttendanceLog : BaseEntity
{
    public string DeviceUserId { get; set; } = string.Empty;
    public string DeviceId { get; set; } = string.Empty;
    public DateTime PunchTimeUtc { get; set; }
    public bool IsProcessed { get; set; }
    public Guid? ProcessedVisitId { get; set; }
    public DateTime ReceivedAtUtc { get; set; }

    public Tenant? Tenant { get; set; }
    public GymVisit? ProcessedVisit { get; set; }
}
