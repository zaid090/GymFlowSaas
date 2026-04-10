using GymFlow.Application.DTOs.Assignments;
using GymFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tenants/{tenantId:guid}/[controller]")]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;

    public AssignmentsController(IAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AssignmentDto>>> GetAll(Guid tenantId, CancellationToken cancellationToken)
    {
        var result = await _assignmentService.GetAllAsync(tenantId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AssignmentDto>> GetById(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var result = await _assignmentService.GetByIdAsync(tenantId, id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<AssignmentDto>> Create(Guid tenantId, [FromBody] CreateAssignmentDto dto, CancellationToken cancellationToken)
    {
        var result = await _assignmentService.CreateAsync(tenantId, dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { tenantId, id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid tenantId, Guid id, [FromBody] UpdateAssignmentDto dto, CancellationToken cancellationToken)
    {
        var updated = await _assignmentService.UpdateAsync(tenantId, id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _assignmentService.DeleteAsync(tenantId, id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
