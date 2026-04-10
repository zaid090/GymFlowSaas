using GymFlow.Application.DTOs.Staff;

namespace GymFlow.Application.Interfaces;

public interface IStaffService
{
    Task<IReadOnlyList<StaffDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<StaffDto?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<StaffDto> CreateAsync(Guid tenantId, CreateStaffDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid tenantId, Guid id, UpdateStaffDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
}
