using Erp.Stock.Application.Dtos;
using Erp.Stock.Application.Interfaces;
using Erp.Stock.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Erp.Stock.Api.Controllers;

[ApiController]
[Route("api/stock/movements")]
[Authorize]
public sealed class StockMovementsController(IStockMovementService service) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "admin,stock")]
    public async Task<ActionResult<List<MovementDto>>> ListRecent(CancellationToken ct) =>
        await service.ListRecentAsync(ct);

    [HttpPost]
    [Authorize(Roles = "internal,admin,stock")]
    public async Task<IActionResult> Apply(StockMovementRequest request, CancellationToken ct)
    {
        var (outcome, error) = await service.ApplyAsync(request, ct);
        return outcome switch
        {
            MovementOutcome.Invalid => BadRequest(new { error }),
            MovementOutcome.Conflict => Conflict(new { error }),
            _ => Ok()
        };
    }
}
