using GymFlow.Application.DTOs.Memberships;
using GymFlow.Application.Interfaces;
using GymFlow.Domain.Entities;
using GymFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.Infrastructure.Services;

public class MembershipService : IMembershipService
{
    private readonly GymFlowDbContext _dbContext;

    public MembershipService(GymFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<MembershipDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Memberships
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId)
            .OrderByDescending(x => x.StartDateUtc)
            .Select(x => Map(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<MembershipDto?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        var membership = await _dbContext.Memberships
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        return membership is null ? null : Map(membership);
    }

    public async Task<IReadOnlyList<MembershipDto>> GetByClientAsync(Guid tenantId, Guid clientId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Memberships
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId && x.ClientId == clientId)
            .OrderByDescending(x => x.StartDateUtc)
            .Select(x => Map(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<MembershipDto> CreateAsync(Guid tenantId, CreateMembershipDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateTenantAndClientAsync(tenantId, dto.ClientId, cancellationToken);
        ValidateDates(dto.StartDateUtc, dto.EndDateUtc);

        var hasActiveMembership = await _dbContext.Memberships.AnyAsync(
            x => x.TenantId == tenantId &&
                 x.ClientId == dto.ClientId &&
                 x.IsActive &&
                 x.Status == MembershipStatus.Active,
            cancellationToken);

        if (hasActiveMembership && dto.IsActive && dto.Status == MembershipStatus.Active)
        {
            throw new InvalidOperationException("Client already has an active membership.");
        }

        var membership = new Membership
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ClientId = dto.ClientId,
            PlanName = dto.PlanName.Trim(),
            FeeAmount = dto.FeeAmount,
            StartDateUtc = ToUtc(dto.StartDateUtc),
            EndDateUtc = ToUtc(dto.EndDateUtc),
            Status = dto.Status,
            AutoRenew = dto.AutoRenew,
            IsActive = dto.IsActive
        };

        _dbContext.Memberships.Add(membership);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Map(membership);
    }

    public async Task<bool> UpdateAsync(Guid tenantId, Guid id, UpdateMembershipDto dto, CancellationToken cancellationToken = default)
    {
        var membership = await _dbContext.Memberships
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        if (membership is null)
        {
            return false;
        }

        ValidateDates(dto.StartDateUtc, dto.EndDateUtc);

        var hasAnotherActiveMembership = await _dbContext.Memberships.AnyAsync(
            x => x.TenantId == tenantId &&
                 x.ClientId == membership.ClientId &&
                 x.Id != id &&
                 x.IsActive &&
                 x.Status == MembershipStatus.Active,
            cancellationToken);

        if (hasAnotherActiveMembership && dto.IsActive && dto.Status == MembershipStatus.Active)
        {
            throw new InvalidOperationException("Client already has another active membership.");
        }

        membership.PlanName = dto.PlanName.Trim();
        membership.FeeAmount = dto.FeeAmount;
        membership.StartDateUtc = ToUtc(dto.StartDateUtc);
        membership.EndDateUtc = ToUtc(dto.EndDateUtc);
        membership.Status = dto.Status;
        membership.AutoRenew = dto.AutoRenew;
        membership.IsActive = dto.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        var membership = await _dbContext.Memberships
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        if (membership is null)
        {
            return false;
        }

        _dbContext.Memberships.Remove(membership);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task ValidateTenantAndClientAsync(Guid tenantId, Guid clientId, CancellationToken cancellationToken)
    {
        var tenantExists = await _dbContext.Tenants.AnyAsync(x => x.Id == tenantId && x.IsActive, cancellationToken);
        if (!tenantExists)
        {
            throw new InvalidOperationException("Tenant not found or inactive.");
        }

        var clientExists = await _dbContext.Clients.AnyAsync(x => x.TenantId == tenantId && x.Id == clientId, cancellationToken);
        if (!clientExists)
        {
            throw new InvalidOperationException("Client not found for tenant.");
        }
    }

    private static void ValidateDates(DateTime startDateUtc, DateTime endDateUtc)
    {
        if (ToUtc(endDateUtc) <= ToUtc(startDateUtc))
        {
            throw new ArgumentException("Membership end date must be after start date.");
        }
    }

    private static DateTime ToUtc(DateTime dateTime)
    {
        return dateTime.Kind == DateTimeKind.Utc ? dateTime : dateTime.ToUniversalTime();
    }

    private static MembershipDto Map(Membership membership)
    {
        return new MembershipDto
        {
            Id = membership.Id,
            TenantId = membership.TenantId,
            ClientId = membership.ClientId,
            PlanName = membership.PlanName,
            FeeAmount = membership.FeeAmount,
            StartDateUtc = membership.StartDateUtc,
            EndDateUtc = membership.EndDateUtc,
            Status = membership.Status,
            AutoRenew = membership.AutoRenew,
            IsActive = membership.IsActive
        };
    }
}