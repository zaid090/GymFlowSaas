using GymFlow.Application.DTOs.Staff;
using GymFlow.Application.Interfaces;
using GymFlow.Domain.Entities;
using GymFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.Infrastructure.Services;

public class StaffService : IStaffService
{
    private readonly GymFlowDbContext _dbContext;

    public StaffService(GymFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<StaffDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Staffs
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId)
            .OrderBy(x => x.FullName)
            .Select(x => Map(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<StaffDto?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        var staff = await _dbContext.Staffs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        return staff is null ? null : Map(staff);
    }

    public async Task<StaffDto> CreateAsync(Guid tenantId, CreateStaffDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureTenantExistsAsync(tenantId, cancellationToken);

        var staff = new Staff
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            FullName = dto.FullName.Trim(),
            StaffType = dto.StaffType,
            Specialty = dto.Specialty?.Trim(),
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            IsActive = dto.IsActive
        };

        _dbContext.Staffs.Add(staff);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Map(staff);
    }

    public async Task<bool> UpdateAsync(Guid tenantId, Guid id, UpdateStaffDto dto, CancellationToken cancellationToken = default)
    {
        var staff = await _dbContext.Staffs
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        if (staff is null)
        {
            return false;
        }

        staff.FullName = dto.FullName.Trim();
        staff.StaffType = dto.StaffType;
        staff.Specialty = dto.Specialty?.Trim();
        staff.Phone = dto.Phone?.Trim();
        staff.Email = dto.Email?.Trim();
        staff.IsActive = dto.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        var staff = await _dbContext.Staffs
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        if (staff is null)
        {
            return false;
        }

        _dbContext.Staffs.Remove(staff);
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

    private static StaffDto Map(Staff staff)
    {
        return new StaffDto
        {
            Id = staff.Id,
            TenantId = staff.TenantId,
            FullName = staff.FullName,
            StaffType = staff.StaffType,
            Specialty = staff.Specialty,
            Phone = staff.Phone,
            Email = staff.Email,
            IsActive = staff.IsActive
        };
    }
}
