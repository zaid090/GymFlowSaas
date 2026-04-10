using System.ComponentModel.DataAnnotations;

namespace GymFlow.Application.DTOs.Clients;

public class CreateClientDto
{
    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress]
    [MaxLength(120)]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [Required]
    [MaxLength(50)]
    public string MemberCode { get; set; } = string.Empty;

    public DateTime JoinedOnUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}

public class UpdateClientDto
{
    [Required]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress]
    [MaxLength(120)]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [Required]
    [MaxLength(50)]
    public string MemberCode { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class ClientDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string MemberCode { get; set; } = string.Empty;
    public DateTime JoinedOnUtc { get; set; }
    public bool IsActive { get; set; }
}
