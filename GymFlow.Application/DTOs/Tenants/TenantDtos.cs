using System.ComponentModel.DataAnnotations;

namespace GymFlow.Application.DTOs.Tenants;

public class CreateTenantDto
{
    [Required]
    [MaxLength(120)]
    public string GymName { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Subdomain { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Plan { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class UpdateTenantDto
{
    [Required]
    [MaxLength(120)]
    public string GymName { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Subdomain { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Plan { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class TenantDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string GymName { get; set; } = string.Empty;
    public string Subdomain { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
