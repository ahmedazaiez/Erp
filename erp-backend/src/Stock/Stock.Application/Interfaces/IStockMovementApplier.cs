using Erp.Stock.Application.Dtos;
using Erp.Stock.Domain.Enums;

namespace Erp.Stock.Application.Interfaces;

/// <summary>Atomic (all lines or none) and idempotent (same reference applied once).</summary>
public interface IStockMovementApplier
{
    Task<(MovementOutcome Outcome, string? Error)> ApplyAsync(StockMovementRequest request, CancellationToken ct);
}
