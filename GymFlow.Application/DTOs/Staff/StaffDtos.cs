using System.ComponentModel.DataAnnotations;
using GymFlow.Domain.Entities;

namespace GymFlow.Application.DTOs.Staff;

public class CreateStaffDto
{
    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public StaffType StaffType { get; set; } = StaffType.Trainer;

    [MaxLength(120)]
    public string? Specialty { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [EmailAddress]
    [MaxLength(120)]
    public string? Email { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateStaffDto
{
    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public StaffType StaffType { get; set; } = StaffType.Trainer;

    [MaxLength(120)]
    public string? Specialty { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [EmailAddress]
    [MaxLength(120)]
    public string? Email { get; set; }

    public bool IsActive { get; set; } = true;
}

public class StaffDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public StaffType StaffType { get; set; }
    public string? Specialty { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}
