using GymFlow.Application.DTOs.Memberships;

namespace GymFlow.Application.Interfaces;

public interface IMembershipService
{
    Task<IReadOnlyList<MembershipDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<MembershipDto?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MembershipDto>> GetByClientAsync(Guid tenantId, Guid clientId, CancellationToken cancellationToken = default);
    Task<MembershipDto> CreateAsync(Guid tenantId, CreateMembershipDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid tenantId, Guid id, UpdateMembershipDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
}