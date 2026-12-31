using Erp.Stock.Application.Dtos;
using Erp.Stock.Application.Interfaces;
using Erp.Stock.Application.Mappers;
using Erp.Stock.Domain.Enums;

namespace Erp.Stock.Application.Services;

public sealed class StockMovementService(IMovementRepository repository, IStockMovementApplier applier)
    : IStockMovementService
{
    public async Task<List<MovementDto>> ListRecentAsync(CancellationToken ct) =>
        (await repository.ListRecentAsync(ct)).Select(m => m.ToDto()).ToList();

    public async Task<(MovementOutcome Outcome, string? Error)> ApplyAsync(
        StockMovementRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Reference) || request.Lines is not { Count: > 0 })
            return (MovementOutcome.Invalid, "Reference and lines are required.");

        return await applier.ApplyAsync(request, ct);
    }
}
