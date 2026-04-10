using GymFlow.Domain.Common;

namespace GymFlow.Domain.Entities;

public class BiometricUser : BaseEntity
{
    public Guid ClientId { get; set; }
    public string DeviceUserId { get; set; } = string.Empty;
    public string? DeviceId { get; set; }

    public Tenant? Tenant { get; set; }
    public Client? Client { get; set; }
}
