using Erp.Stock.Application.Dtos;
using Erp.Stock.Domain.Enums;

namespace Erp.Stock.Application.Interfaces;

public interface IStockMovementService
{
    Task<List<MovementDto>> ListRecentAsync(CancellationToken ct);
    Task<(MovementOutcome Outcome, string? Error)> ApplyAsync(StockMovementRequest request, CancellationToken ct);
}
