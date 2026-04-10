using GymFlow.Application.DTOs.Prospects;

namespace GymFlow.Application.Interfaces;

public interface IProspectService
{
    Task<IReadOnlyList<ProspectDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<ProspectDto?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<ProspectDto> CreateAsync(Guid tenantId, CreateProspectDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid tenantId, Guid id, UpdateProspectDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProspectFollowUpDto>> GetFollowUpsAsync(Guid tenantId, Guid prospectId, CancellationToken cancellationToken = default);
    Task<ProspectFollowUpDto> AddFollowUpAsync(Guid tenantId, Guid prospectId, CreateProspectFollowUpDto dto, CancellationToken cancellationToken = default);
}