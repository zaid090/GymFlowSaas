using GymFlow.Application.DTOs.Prospects;
using GymFlow.Application.Interfaces;
using GymFlow.Domain.Entities;
using GymFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.Infrastructure.Services;

public class ProspectService : IProspectService
{
    private readonly GymFlowDbContext _dbContext;

    public ProspectService(GymFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ProspectDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Prospects
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId)
            .OrderByDescending(x => x.InquiryOnUtc)
            .Select(x => Map(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProspectDto?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        var prospect = await _dbContext.Prospects
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        return prospect is null ? null : Map(prospect);
    }

    public async Task<ProspectDto> CreateAsync(Guid tenantId, CreateProspectDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureTenantExistsAsync(tenantId, cancellationToken);

        var prospect = new Prospect
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            Source = dto.Source?.Trim(),
            Notes = dto.Notes?.Trim(),
            InquiryOnUtc = dto.InquiryOnUtc.Kind == DateTimeKind.Utc ? dto.InquiryOnUtc : dto.InquiryOnUtc.ToUniversalTime(),
            Status = ProspectStatus.Prospect,
            ConvertedClientId = null
        };

        _dbContext.Prospects.Add(prospect);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Map(prospect);
    }

    public async Task<bool> UpdateAsync(Guid tenantId, Guid id, UpdateProspectDto dto, CancellationToken cancellationToken = default)
    {
        var prospect = await _dbContext.Prospects
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        if (prospect is null)
        {
            return false;
        }

        if (dto.ConvertedClientId.HasValue)
        {
            var clientExists = await _dbContext.Clients.AnyAsync(
                x => x.TenantId == tenantId && x.Id == dto.ConvertedClientId.Value,
                cancellationToken);

            if (!clientExists)
            {
                throw new InvalidOperationException("Converted client not found for tenant.");
            }
        }

        prospect.FullName = dto.FullName.Trim();
        prospect.Phone = dto.Phone?.Trim();
        prospect.Email = dto.Email?.Trim();
        prospect.Source = dto.Source?.Trim();
        prospect.Notes = dto.Notes?.Trim();
        prospect.Status = dto.Status;
        prospect.ConvertedClientId = dto.ConvertedClientId;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        var prospect = await _dbContext.Prospects
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        if (prospect is null)
        {
            return false;
        }

        _dbContext.Prospects.Remove(prospect);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<ProspectFollowUpDto>> GetFollowUpsAsync(Guid tenantId, Guid prospectId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProspectFollowUps
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId && x.ProspectId == prospectId)
            .OrderByDescending(x => x.FollowedUpOnUtc)
            .Select(x => Map(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProspectFollowUpDto> AddFollowUpAsync(Guid tenantId, Guid prospectId, CreateProspectFollowUpDto dto, CancellationToken cancellationToken = default)
    {
        var prospectExists = await _dbContext.Prospects.AnyAsync(
            x => x.TenantId == tenantId && x.Id == prospectId,
            cancellationToken);

        if (!prospectExists)
        {
            throw new InvalidOperationException("Prospect not found for tenant.");
        }

        var receptionistExists = await _dbContext.Staffs.AnyAsync(
            x => x.TenantId == tenantId && x.Id == dto.ReceptionStaffId && x.IsActive && x.StaffType == StaffType.Receptionist,
            cancellationToken);

        if (!receptionistExists)
        {
            throw new InvalidOperationException("Reception staff not found or inactive for tenant.");
        }

        var followUp = new ProspectFollowUp
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ProspectId = prospectId,
            ReceptionStaffId = dto.ReceptionStaffId,
            FollowedUpOnUtc = dto.FollowedUpOnUtc.Kind == DateTimeKind.Utc ? dto.FollowedUpOnUtc : dto.FollowedUpOnUtc.ToUniversalTime(),
            Outcome = dto.Outcome.Trim(),
            Notes = dto.Notes?.Trim(),
            NextFollowUpOnUtc = dto.NextFollowUpOnUtc?.ToUniversalTime()
        };

        _dbContext.ProspectFollowUps.Add(followUp);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Map(followUp);
    }

    private async Task EnsureTenantExistsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Tenants.AnyAsync(x => x.Id == tenantId && x.IsActive, cancellationToken);
        if (!exists)
        {
            throw new InvalidOperationException("Tenant not found or inactive.");
        }
    }

    private static ProspectDto Map(Prospect prospect)
    {
        return new ProspectDto
        {
            Id = prospect.Id,
            TenantId = prospect.TenantId,
            FullName = prospect.FullName,
            Phone = prospect.Phone,
            Email = prospect.Email,
            Source = prospect.Source,
            Notes = prospect.Notes,
            InquiryOnUtc = prospect.InquiryOnUtc,
            Status = prospect.Status,
            ConvertedClientId = prospect.ConvertedClientId
        };
    }

    private static ProspectFollowUpDto Map(ProspectFollowUp followUp)
    {
        return new ProspectFollowUpDto
        {
            Id = followUp.Id,
            TenantId = followUp.TenantId,
            ProspectId = followUp.ProspectId,
            ReceptionStaffId = followUp.ReceptionStaffId,
            FollowedUpOnUtc = followUp.FollowedUpOnUtc,
            Outcome = followUp.Outcome,
            Notes = followUp.Notes,
            NextFollowUpOnUtc = followUp.NextFollowUpOnUtc
        };
    }
}