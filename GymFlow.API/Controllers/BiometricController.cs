using GymFlow.Application.DTOs.Attendance;
using GymFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymFlow.API.Controllers;

[ApiController]
[Route("api/biometric")]
public class BiometricController : ControllerBase
{
    private readonly IAttendanceService _attendanceService;

    public BiometricController(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    [HttpPost("attendance")]
    public async Task<ActionResult<AttendanceIngestResultDto>> IngestAttendance(
        [FromBody] AttendanceIngestRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _attendanceService.ProcessAttendanceAsync(request, cancellationToken);
        return Ok(result);
    }
}
