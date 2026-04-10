using GymFlow.Application.DTOs.Prospects;
using GymFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tenants/{tenantId:guid}/[controller]")]
public class ProspectsController : ControllerBase
{
    private readonly IProspectService _prospectService;

    public ProspectsController(IProspectService prospectService)
    {
        _prospectService = prospectService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProspectDto>>> GetAll(Guid tenantId, CancellationToken cancellationToken)
    {
        var result = await _prospectService.GetAllAsync(tenantId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProspectDto>> GetById(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var result = await _prospectService.GetByIdAsync(tenantId, id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ProspectDto>> Create(Guid tenantId, [FromBody] CreateProspectDto dto, CancellationToken cancellationToken)
    {
        var result = await _prospectService.CreateAsync(tenantId, dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { tenantId, id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid tenantId, Guid id, [FromBody] UpdateProspectDto dto, CancellationToken cancellationToken)
    {
        var updated = await _prospectService.UpdateAsync(tenantId, id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _prospectService.DeleteAsync(tenantId, id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("{prospectId:guid}/followups")]
    public async Task<ActionResult<IReadOnlyList<ProspectFollowUpDto>>> GetFollowUps(Guid tenantId, Guid prospectId, CancellationToken cancellationToken)
    {
        var result = await _prospectService.GetFollowUpsAsync(tenantId, prospectId, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{prospectId:guid}/followups")]
    public async Task<ActionResult<ProspectFollowUpDto>> AddFollowUp(Guid tenantId, Guid prospectId, [FromBody] CreateProspectFollowUpDto dto, CancellationToken cancellationToken)
    {
        var result = await _prospectService.AddFollowUpAsync(tenantId, prospectId, dto, cancellationToken);
        return CreatedAtAction(nameof(GetFollowUps), new { tenantId, prospectId }, result);
    }
}