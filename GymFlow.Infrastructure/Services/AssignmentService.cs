using GymFlow.Application.DTOs.Assignments;
using GymFlow.Application.Interfaces;
using GymFlow.Domain.Entities;
using GymFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.Infrastructure.Services;

public class AssignmentService : IAssignmentService
{
    private readonly GymFlowDbContext _dbContext;

    public AssignmentService(GymFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<AssignmentDto>> GetAllAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ClientAssignments
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId)
            .OrderByDescending(x => x.AssignedOnUtc)
            .Select(x => Map(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<AssignmentDto?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        var assignment = await _dbContext.ClientAssignments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        return assignment is null ? null : Map(assignment);
    }

    public async Task<AssignmentDto> CreateAsync(Guid tenantId, CreateAssignmentDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateReferencesAsync(tenantId, dto.ClientId, dto.StaffId, cancellationToken);

        var assignment = new ClientAssignment
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            ClientId = dto.ClientId,
            StaffId = dto.StaffId,
            AssignedOnUtc = dto.AssignedOnUtc,
            IsActive = dto.IsActive
        };

        _dbContext.ClientAssignments.Add(assignment);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Map(assignment);
    }

    public async Task<bool> UpdateAsync(Guid tenantId, Guid id, UpdateAssignmentDto dto, CancellationToken cancellationToken = default)
    {
        var assignment = await _dbContext.ClientAssignments
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        if (assignment is null)
        {
            return false;
        }

        await ValidateReferencesAsync(tenantId, dto.ClientId, dto.StaffId, cancellationToken);

        assignment.ClientId = dto.ClientId;
        assignment.StaffId = dto.StaffId;
        assignment.IsActive = dto.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid tenantId, Guid id, CancellationToken cancellationToken = default)
    {
        var assignment = await _dbContext.ClientAssignments
            .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == id, cancellationToken);

        if (assignment is null)
        {
            return false;
        }

        _dbContext.ClientAssignments.Remove(assignment);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task ValidateReferencesAsync(Guid tenantId, Guid clientId, Guid staffId, CancellationToken cancellationToken)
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

        var staffExists = await _dbContext.Staffs.AnyAsync(x => x.TenantId == tenantId && x.Id == staffId, cancellationToken);
        if (!staffExists)
        {
            throw new InvalidOperationException("Staff not found for tenant.");
        }
    }

    private static AssignmentDto Map(ClientAssignment assignment)
    {
        return new AssignmentDto
        {
            Id = assignment.Id,
            TenantId = assignment.TenantId,
            ClientId = assignment.ClientId,
            StaffId = assignment.StaffId,
            AssignedOnUtc = assignment.AssignedOnUtc,
            IsActive = assignment.IsActive
        };
    }
}
