using System.ComponentModel.DataAnnotations;
using GymFlow.Domain.Entities;

namespace GymFlow.Application.DTOs.Memberships;

public class CreateMembershipDto
{
    [Required]
    public Guid ClientId { get; set; }

    [Required]
    [MaxLength(120)]
    public string PlanName { get; set; } = string.Empty;

    [Range(0, 99999999)]
    public decimal FeeAmount { get; set; }

    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
    public bool AutoRenew { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateMembershipDto
{
    [Required]
    [MaxLength(120)]
    public string PlanName { get; set; } = string.Empty;

    [Range(0, 99999999)]
    public decimal FeeAmount { get; set; }

    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
    public bool AutoRenew { get; set; }
    public bool IsActive { get; set; } = true;
}

public class MembershipDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ClientId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public decimal FeeAmount { get; set; }
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public MembershipStatus Status { get; set; }
    public bool AutoRenew { get; set; }
    public bool IsActive { get; set; }
}