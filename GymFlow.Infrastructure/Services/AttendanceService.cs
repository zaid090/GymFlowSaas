using GymFlow.Application.DTOs.Attendance;
using GymFlow.Application.Interfaces;
using GymFlow.Domain.Entities;
using GymFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.Infrastructure.Services;

public class AttendanceService : IAttendanceService
{
    private static readonly TimeSpan DuplicateWindow = TimeSpan.FromHours(2);
    private readonly GymFlowDbContext _dbContext;

    public AttendanceService(GymFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<AttendanceIngestResultDto> ProcessAttendanceAsync(AttendanceIngestRequestDto request, CancellationToken cancellationToken = default)
    {
        var tenantExists = await _dbContext.Tenants
            .AnyAsync(x => x.Id == request.TenantId && x.IsActive, cancellationToken);

        if (!tenantExists)
        {
            throw new InvalidOperationException("Tenant not found or inactive.");
        }

        var punchTimeUtc = request.PunchTime.Kind == DateTimeKind.Utc
            ? request.PunchTime
            : request.PunchTime.ToUniversalTime();

        var log = new AttendanceLog
        {
            Id = Guid.NewGuid(),
            TenantId = request.TenantId,
            DeviceUserId = request.DeviceUserId.Trim(),
            DeviceId = request.DeviceId.Trim(),
            PunchTimeUtc = punchTimeUtc,
            ReceivedAtUtc = DateTime.UtcNow,
            IsProcessed = false
        };

        _dbContext.AttendanceLogs.Add(log);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var biometricUser = await _dbContext.BiometricUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TenantId == request.TenantId &&
                x.DeviceUserId == request.DeviceUserId,
                cancellationToken);

        if (biometricUser is null)
        {
            return new AttendanceIngestResultDto
            {
                AttendanceLogId = log.Id,
                VisitCreated = false,
                IgnoredAsDuplicate = false,
                VisitId = null,
                Message = "Attendance log captured. No biometric mapping found."
            };
        }

        var latestVisit = await _dbContext.GymVisits
            .AsNoTracking()
            .Where(x => x.TenantId == request.TenantId && x.ClientId == biometricUser.ClientId)
            .OrderByDescending(x => x.VisitTimeUtc)
            .FirstOrDefaultAsync(cancellationToken);

        var isDuplicate = latestVisit is not null &&
                          Math.Abs((latestVisit.VisitTimeUtc - punchTimeUtc).TotalMinutes) < DuplicateWindow.TotalMinutes;

        if (isDuplicate)
        {
            log.IsProcessed = true;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new AttendanceIngestResultDto
            {
                AttendanceLogId = log.Id,
                VisitCreated = false,
                IgnoredAsDuplicate = true,
                VisitId = null,
                Message = "Duplicate punch ignored (within 2 hours)."
            };
        }

        var visit = new GymVisit
        {
            Id = Guid.NewGuid(),
            TenantId = request.TenantId,
            ClientId = biometricUser.ClientId,
            VisitTimeUtc = punchTimeUtc,
            DeviceId = request.DeviceId.Trim(),
            SourceAttendanceLogId = log.Id
        };

        _dbContext.GymVisits.Add(visit);
        log.IsProcessed = true;
        log.ProcessedVisitId = visit.Id;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new AttendanceIngestResultDto
        {
            AttendanceLogId = log.Id,
            VisitCreated = true,
            IgnoredAsDuplicate = false,
            VisitId = visit.Id,
            Message = "Attendance processed and gym visit created."
        };
    }
}
