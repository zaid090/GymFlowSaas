using GymFlow.Application.DTOs.Tenants;
using GymFlow.Application.Interfaces;
using GymFlow.Domain.Entities;
using GymFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.Infrastructure.Services;

public class TenantService : ITenantService
{
    private readonly GymFlowDbContext _dbContext;

    public TenantService(GymFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<TenantDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tenants
            .AsNoTracking()
            .OrderBy(x => x.GymName)
            .Select(x => Map(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<TenantDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tenant = await _dbContext.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return tenant is null ? null : Map(tenant);
    }

    public async Task<TenantDto> CreateAsync(CreateTenantDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.GymName) || string.IsNullOrWhiteSpace(dto.Subdomain))
        {
            throw new ArgumentException("Gym name and subdomain are required.");
        }

        var exists = await _dbContext.Tenants.AnyAsync(x => x.Subdomain == dto.Subdomain, cancellationToken);
        if (exists)
        {
            throw new InvalidOperationException("Subdomain already exists.");
        }

        var tenantId = Guid.NewGuid();
        var tenant = new Tenant
        {
            Id = tenantId,
            TenantId = tenantId,
            GymName = dto.GymName.Trim(),
            Subdomain = dto.Subdomain.Trim().ToLowerInvariant(),
            Plan = dto.Plan.Trim(),
            IsActive = dto.IsActive
        };

        _dbContext.Tenants.Add(tenant);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Map(tenant);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateTenantDto dto, CancellationToken cancellationToken = default)
    {
        var tenant = await _dbContext.Tenants.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (tenant is null)
        {
            return false;
        }

        var subdomainExists = await _dbContext.Tenants
            .AnyAsync(x => x.Subdomain == dto.Subdomain && x.Id != id, cancellationToken);
        if (subdomainExists)
        {
            throw new InvalidOperationException("Subdomain already exists.");
        }

        tenant.GymName = dto.GymName.Trim();
        tenant.Subdomain = dto.Subdomain.Trim().ToLowerInvariant();
        tenant.Plan = dto.Plan.Trim();
        tenant.IsActive = dto.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tenant = await _dbContext.Tenants.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (tenant is null)
        {
            return false;
        }

        _dbContext.Tenants.Remove(tenant);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static TenantDto Map(Tenant tenant)
    {
        return new TenantDto
        {
            Id = tenant.Id,
            TenantId = tenant.TenantId,
            GymName = tenant.GymName,
            Subdomain = tenant.Subdomain,
            Plan = tenant.Plan,
            IsActive = tenant.IsActive
        };
    }
}
