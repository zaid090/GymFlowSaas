using GymFlow.Application.DTOs.Clients;
using GymFlow.Application.Interfaces;
using GymFlow.Domain.Entities;
using GymFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.Infrastructure.Services;

public class ClientService : IClientService
{
    private readonly GymFlowDbContext _dbContext;

    public ClientService(GymFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ClientDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Clients
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId)
            .OrderBy(x => x.FullName)
            .Select(x => Map(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<ClientDto?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        var client = await _dbContext.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        return client is null ? null : Map(client);
    }

    public async Task<ClientDto> CreateAsync(Guid tenantId, CreateClientDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureTenantExistsAsync(tenantId, cancellationToken);

        var duplicateCode = await _dbContext.Clients
            .AnyAsync(x => x.TenantId == tenantId && x.MemberCode == dto.MemberCode, cancellationToken);

        if (duplicateCode)
        {
            throw new InvalidOperationException("Member code already exists for this tenant.");
        }

        var client = new Client
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            FullName = dto.FullName.Trim(),
            Email = dto.Email?.Trim(),
            Phone = dto.Phone?.Trim(),
            MemberCode = dto.MemberCode.Trim(),
            JoinedOnUtc = dto.JoinedOnUtc,
            IsActive = dto.IsActive
        };

        _dbContext.Clients.Add(client);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Map(client);
    }

    public async Task<bool> UpdateAsync(Guid tenantId, Guid id, UpdateClientDto dto, CancellationToken cancellationToken = default)
    {
        var client = await _dbContext.Clients
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        if (client is null)
        {
            return false;
        }

        var duplicateCode = await _dbContext.Clients
            .AnyAsync(x => x.TenantId == tenantId && x.MemberCode == dto.MemberCode && x.Id != id, cancellationToken);

        if (duplicateCode)
        {
            throw new InvalidOperationException("Member code already exists for this tenant.");
        }

        client.FullName = dto.FullName.Trim();
        client.Email = dto.Email?.Trim();
        client.Phone = dto.Phone?.Trim();
        client.MemberCode = dto.MemberCode.Trim();
        client.IsActive = dto.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        var client = await _dbContext.Clients
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        if (client is null)
        {
            return false;
        }

        _dbContext.Clients.Remove(client);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task EnsureTenantExistsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Tenants.AnyAsync(x => x.Id == tenantId && x.IsActive, cancellationToken);
        if (!exists)
        {
            throw new InvalidOperationException("Tenant not found or inactive.");
        }
    }

    private static ClientDto Map(Client client)
    {
        return new ClientDto
        {
            Id = client.Id,
            TenantId = client.TenantId,
            FullName = client.FullName,
            Email = client.Email,
            Phone = client.Phone,
            MemberCode = client.MemberCode,
            JoinedOnUtc = client.JoinedOnUtc,
            IsActive = client.IsActive
        };
    }
}
