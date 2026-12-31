using Erp.Sales.Application.Dtos;
using Erp.Sales.Application.Enums;
using Erp.Sales.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Erp.Sales.Api.Controllers;

[ApiController]
[Route("api/sales")]
[Authorize(Roles = "admin,sales")]
public sealed class SalesController(ISaleService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SaleDto>>> List(CancellationToken ct) =>
        await service.ListAsync(ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SaleDto>> Get(Guid id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } sale ? Ok(sale) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(SaleInput input, CancellationToken ct)
    {
        var (sale, error) = await service.CreateAsync(input, ct);
        if (error is not null) return BadRequest(new { error });
        return Created($"/api/sales/{sale!.Id}", sale);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, SaleInput input, CancellationToken ct)
    {
        var (sale, error, outcome) = await service.UpdateAsync(id, input, ct);
        return outcome switch
        {
            SaleUpdateOutcome.Updated => Ok(sale),
            SaleUpdateOutcome.NotFound => NotFound(),
            SaleUpdateOutcome.NotDraft => Conflict(new { error }),
            _ => BadRequest(new { error })
        };
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var outcome = await service.DeleteAsync(id, ct);
        return outcome switch
        {
            SaleDeleteOutcome.Deleted => NoContent(),
            SaleDeleteOutcome.NotFound => NotFound(),
            _ => Conflict(new { error = "Only draft sales can be deleted." })
        };
    }

    // Async: 202 while Stock processes the movement; poll GET to see Confirmed (or Draft if rejected).
    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken ct)
    {
        var (sale, outcome) = await service.ConfirmAsync(id, ct);
        return outcome switch
        {
            ConfirmOutcome.NotFound => NotFound(),
            ConfirmOutcome.AlreadyConfirmed => Ok(sale),
            _ => Accepted(sale)
        };
    }
}
