using GymFlow.Domain.Common;

namespace GymFlow.Domain.Entities;

public class Tenant : BaseEntity
{
    public string GymName { get; set; } = string.Empty;
    public string Subdomain { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Staff> Staffs { get; set; } = new List<Staff>();
    public ICollection<Client> Clients { get; set; } = new List<Client>();
    public ICollection<Prospect> Prospects { get; set; } = new List<Prospect>();
    public ICollection<ProspectFollowUp> ProspectFollowUps { get; set; } = new List<ProspectFollowUp>();
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
    public ICollection<ClientAssignment> ClientAssignments { get; set; } = new List<ClientAssignment>();
    public ICollection<BiometricUser> BiometricUsers { get; set; } = new List<BiometricUser>();
    public ICollection<AttendanceLog> AttendanceLogs { get; set; } = new List<AttendanceLog>();
    public ICollection<GymVisit> GymVisits { get; set; } = new List<GymVisit>();
}
