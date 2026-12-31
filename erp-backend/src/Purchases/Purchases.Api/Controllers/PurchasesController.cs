using Erp.Purchases.Application.Dtos;
using Erp.Purchases.Application.Enums;
using Erp.Purchases.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Erp.Purchases.Api.Controllers;

[ApiController]
[Route("api/purchases")]
[Authorize(Roles = "admin,purchasing")]
public sealed class PurchasesController(IPurchaseService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PurchaseDto>>> List(CancellationToken ct) =>
        await service.ListAsync(ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PurchaseDto>> Get(Guid id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } purchase ? Ok(purchase) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(PurchaseInput input, CancellationToken ct)
    {
        var (purchase, error) = await service.CreateAsync(input, ct);
        if (error is not null) return BadRequest(new { error });
        return Created($"/api/purchases/{purchase!.Id}", purchase);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, PurchaseInput input, CancellationToken ct)
    {
        var (purchase, error, outcome) = await service.UpdateAsync(id, input, ct);
        return outcome switch
        {
            PurchaseUpdateOutcome.Updated => Ok(purchase),
            PurchaseUpdateOutcome.NotFound => NotFound(),
            PurchaseUpdateOutcome.NotDraft => Conflict(new { error }),
            _ => BadRequest(new { error })
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var outcome = await service.DeleteAsync(id, ct);
        return outcome switch
        {
            PurchaseDeleteOutcome.Deleted => NoContent(),
            PurchaseDeleteOutcome.NotFound => NotFound(),
            _ => Conflict(new { error = "Only draft purchases can be deleted." })
        };
    }

    // Async: 202 while Stock processes the movement; poll GET to see Received (or Draft if rejected).
    [HttpPost("{id:guid}/receive")]
    public async Task<IActionResult> Receive(Guid id, CancellationToken ct)
    {
        var (purchase, outcome) = await service.ReceiveAsync(id, ct);
        return outcome switch
        {
            ReceiveOutcome.NotFound => NotFound(),
            ReceiveOutcome.AlreadyReceived => Ok(purchase),
            _ => Accepted(purchase)
        };
    }
}
