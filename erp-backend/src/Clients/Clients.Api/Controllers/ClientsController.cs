using Erp.Clients.Application.Dtos;
using Erp.Clients.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Erp.Clients.Api.Controllers;

[ApiController]
[Route("api/clients")]
[Authorize(Roles = "admin,sales,internal")]
public sealed class ClientsController(IClientService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ClientDto>>> List(CancellationToken ct) =>
        await service.ListAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientDto>> Get(int id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } client ? Ok(client) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(ClientInput input, CancellationToken ct)
    {
        var (client, error) = await service.CreateAsync(input, ct);
        if (error is not null) return BadRequest(new { error });
        return Created($"/api/clients/{client!.Id}", client);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClientInput input, CancellationToken ct)
    {
        var (client, error) = await service.UpdateAsync(id, input, ct);
        if (error is not null) return BadRequest(new { error });
        return client is null ? NotFound() : Ok(client);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
