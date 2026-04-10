using GymFlow.Domain.Common;

namespace GymFlow.Domain.Entities;

public class Membership : BaseEntity
{
    public Guid ClientId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public decimal FeeAmount { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
    public bool AutoRenew { get; set; }
    public bool IsActive { get; set; } = true;

    public Tenant? Tenant { get; set; }
    public Client? Client { get; set; }
}