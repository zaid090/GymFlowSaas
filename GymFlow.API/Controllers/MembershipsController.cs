using GymFlow.Application.DTOs.Memberships;
using GymFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tenants/{tenantId:guid}/[controller]")]
public class MembershipsController : ControllerBase
{
    private readonly IMembershipService _membershipService;

    public MembershipsController(IMembershipService membershipService)
    {
        _membershipService = membershipService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MembershipDto>>> GetAll(Guid tenantId, CancellationToken cancellationToken)
    {
        var result = await _membershipService.GetAllAsync(tenantId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MembershipDto>> GetById(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var result = await _membershipService.GetByIdAsync(tenantId, id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("client/{clientId:guid}")]
    public async Task<ActionResult<IReadOnlyList<MembershipDto>>> GetByClient(Guid tenantId, Guid clientId, CancellationToken cancellationToken)
    {
        var result = await _membershipService.GetByClientAsync(tenantId, clientId, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<MembershipDto>> Create(Guid tenantId, [FromBody] CreateMembershipDto dto, CancellationToken cancellationToken)
    {
        var result = await _membershipService.CreateAsync(tenantId, dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { tenantId, id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid tenantId, Guid id, [FromBody] UpdateMembershipDto dto, CancellationToken cancellationToken)
    {
        var updated = await _membershipService.UpdateAsync(tenantId, id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _membershipService.DeleteAsync(tenantId, id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}