using GymFlow.Domain.Common;

namespace GymFlow.Domain.Entities;

public class Client : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string MemberCode { get; set; } = string.Empty;
    public DateTime JoinedOnUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public Tenant? Tenant { get; set; }
    public ICollection<ClientAssignment> ClientAssignments { get; set; } = new List<ClientAssignment>();
    public ICollection<BiometricUser> BiometricUsers { get; set; } = new List<BiometricUser>();
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    public ICollection<Prospect> ConvertedFromProspects { get; set; } = new List<Prospect>();
    public ICollection<GymVisit> GymVisits { get; set; } = new List<GymVisit>();
}
