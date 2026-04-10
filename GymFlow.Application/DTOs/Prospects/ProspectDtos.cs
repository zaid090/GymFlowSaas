using System.ComponentModel.DataAnnotations;
using GymFlow.Domain.Entities;

namespace GymFlow.Application.DTOs.Prospects;

public class CreateProspectDto
{
    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Phone { get; set; }

    [EmailAddress]
    [MaxLength(120)]
    public string? Email { get; set; }

    [MaxLength(120)]
    public string? Source { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime InquiryOnUtc { get; set; } = DateTime.UtcNow;
}

public class UpdateProspectDto
{
    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Phone { get; set; }

    [EmailAddress]
    [MaxLength(120)]
    public string? Email { get; set; }

    [MaxLength(120)]
    public string? Source { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public ProspectStatus Status { get; set; } = ProspectStatus.Prospect;
    public Guid? ConvertedClientId { get; set; }
}

public class ProspectDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Source { get; set; }
    public string? Notes { get; set; }
    public DateTime InquiryOnUtc { get; set; }
    public ProspectStatus Status { get; set; }
    public Guid? ConvertedClientId { get; set; }
}

public class CreateProspectFollowUpDto
{
    [Required]
    public Guid ReceptionStaffId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Outcome { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime FollowedUpOnUtc { get; set; } = DateTime.UtcNow;
    public DateTime? NextFollowUpOnUtc { get; set; }
}

public class ProspectFollowUpDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ProspectId { get; set; }
    public Guid ReceptionStaffId { get; set; }
    public DateTime FollowedUpOnUtc { get; set; }
    public string Outcome { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime? NextFollowUpOnUtc { get; set; }
}