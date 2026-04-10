using GymFlow.Application.DTOs.Staff;
using GymFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tenants/{tenantId:guid}/[controller]")]
public class StaffsController : ControllerBase
{
    private readonly IStaffService _staffService;

    public StaffsController(IStaffService staffService)
    {
        _staffService = staffService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StaffDto>>> GetAll(Guid tenantId, CancellationToken cancellationToken)
    {
        var result = await _staffService.GetAllAsync(tenantId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StaffDto>> GetById(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var result = await _staffService.GetByIdAsync(tenantId, id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<StaffDto>> Create(Guid tenantId, [FromBody] CreateStaffDto dto, CancellationToken cancellationToken)
    {
        var result = await _staffService.CreateAsync(tenantId, dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { tenantId, id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid tenantId, Guid id, [FromBody] UpdateStaffDto dto, CancellationToken cancellationToken)
    {
        var updated = await _staffService.UpdateAsync(tenantId, id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _staffService.DeleteAsync(tenantId, id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
