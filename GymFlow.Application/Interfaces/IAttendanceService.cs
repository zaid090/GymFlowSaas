using GymFlow.Application.DTOs.Attendance;

namespace GymFlow.Application.Interfaces;

public interface IAttendanceService
{
    Task<AttendanceIngestResultDto> ProcessAttendanceAsync(AttendanceIngestRequestDto request, CancellationToken cancellationToken = default);
}
