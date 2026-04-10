using GymFlow.Domain.Common;

namespace GymFlow.Domain.Entities;

public class Staff : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public StaffType StaffType { get; set; } = StaffType.Trainer;
    public string? Specialty { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;

    public Tenant? Tenant { get; set; }
    public ICollection<ClientAssignment> ClientAssignments { get; set; } = new List<ClientAssignment>();
    public ICollection<ProspectFollowUp> ProspectFollowUps { get; set; } = new List<ProspectFollowUp>();
}
