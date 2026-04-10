using GymFlow.Application.DTOs.Assignments;

namespace GymFlow.Application.Interfaces;

public interface IAssignmentService
{
    Task<IReadOnlyList<AssignmentDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<AssignmentDto?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<AssignmentDto> CreateAsync(Guid tenantId, CreateAssignmentDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid tenantId, Guid id, UpdateAssignmentDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
}
