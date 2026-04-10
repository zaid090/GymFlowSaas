using GymFlow.Domain.Common;

namespace GymFlow.Domain.Entities;

public class ClientAssignment : BaseEntity
{
    public Guid ClientId { get; set; }
    public Guid StaffId { get; set; }
    public DateTime AssignedOnUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public Tenant? Tenant { get; set; }
    public Client? Client { get; set; }
    public Staff? Staff { get; set; }
}
