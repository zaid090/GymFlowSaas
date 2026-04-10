using GymFlow.Domain.Common;

namespace GymFlow.Domain.Entities;

public class Prospect : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Source { get; set; }
    public string? Notes { get; set; }
    public DateTime InquiryOnUtc { get; set; }
    public ProspectStatus Status { get; set; } = ProspectStatus.Prospect;
    public Guid? ConvertedClientId { get; set; }

    public Tenant? Tenant { get; set; }
    public Client? ConvertedClient { get; set; }
    public ICollection<ProspectFollowUp> FollowUps { get; set; } = new List<ProspectFollowUp>();
}