using GymFlow.Application.DTOs.Clients;
using GymFlow.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymFlow.API.Controllers;

[ApiController]
[Authorize]
[Route("api/tenants/{tenantId:guid}/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientDto>>> GetAll(Guid tenantId, CancellationToken cancellationToken)
    {
        var result = await _clientService.GetAllAsync(tenantId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClientDto>> GetById(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var result = await _clientService.GetByIdAsync(tenantId, id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(Guid tenantId, [FromBody] CreateClientDto dto, CancellationToken cancellationToken)
    {
        var result = await _clientService.CreateAsync(tenantId, dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { tenantId, id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid tenantId, Guid id, [FromBody] UpdateClientDto dto, CancellationToken cancellationToken)
    {
        var updated = await _clientService.UpdateAsync(tenantId, id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid tenantId, Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _clientService.DeleteAsync(tenantId, id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
