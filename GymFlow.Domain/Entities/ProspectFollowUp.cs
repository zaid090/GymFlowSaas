using GymFlow.Domain.Common;

namespace GymFlow.Domain.Entities;

public class ProspectFollowUp : BaseEntity
{
    public Guid ProspectId { get; set; }
    public Guid ReceptionStaffId { get; set; }
    public DateTime FollowedUpOnUtc { get; set; }
    public string Outcome { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime? NextFollowUpOnUtc { get; set; }

    public Tenant? Tenant { get; set; }
    public Prospect? Prospect { get; set; }
    public Staff? ReceptionStaff { get; set; }
}