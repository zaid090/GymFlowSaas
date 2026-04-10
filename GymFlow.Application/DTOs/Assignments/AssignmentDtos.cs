using System.ComponentModel.DataAnnotations;

namespace GymFlow.Application.DTOs.Assignments;

public class CreateAssignmentDto
{
    [Required]
    public Guid ClientId { get; set; }

    [Required]
    public Guid StaffId { get; set; }

    public DateTime AssignedOnUtc { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}

public class UpdateAssignmentDto
{
    [Required]
    public Guid ClientId { get; set; }

    [Required]
    public Guid StaffId { get; set; }

    public bool IsActive { get; set; } = true;
}

public class AssignmentDto
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid ClientId { get; set; }
    public Guid StaffId { get; set; }
    public DateTime AssignedOnUtc { get; set; }
    public bool IsActive { get; set; }
}
