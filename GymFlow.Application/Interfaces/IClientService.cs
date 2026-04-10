using GymFlow.Application.DTOs.Clients;

namespace GymFlow.Application.Interfaces;

public interface IClientService
{
    Task<IReadOnlyList<ClientDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task<ClientDto?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
    Task<ClientDto> CreateAsync(Guid tenantId, CreateClientDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid tenantId, Guid id, UpdateClientDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default);
}
