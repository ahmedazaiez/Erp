using Erp.Stock.Application.Dtos;
using Erp.Stock.Application.Interfaces;
using Erp.Stock.Domain.Entities;
using Erp.Stock.Domain.Enums;
using Erp.Stock.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Erp.Stock.Infrastructure.Repositories;

public sealed class StockMovementApplier(StockDbContext db) : IStockMovementApplier
{
    public async Task<(MovementOutcome Outcome, string? Error)> ApplyAsync(
        StockMovementRequest request, CancellationToken ct)
    {
        Task<bool> AlreadyApplied() => db.Movements.AnyAsync(m => m.Reference == request.Reference, ct);
        if (await AlreadyApplied()) return (MovementOutcome.AlreadyApplied, null);

        // Fixed order avoids deadlocks between concurrent requests.
        var lines = request.Lines.GroupBy(l => l.ProductId)
            .Select(g => new { ProductId = g.Key, Delta = g.Sum(x => x.Delta) })
            .OrderBy(l => l.ProductId)
            .ToList();

        await using var tx = await db.Database.BeginTransactionAsync(ct);
        foreach (var line in lines)
        {
            // Check and update in one SQL statement, so stock can never go negative.
            var updated = await db.Products
                .Where(p => p.Id == line.ProductId && p.Quantity + line.Delta >= 0)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Quantity, p => p.Quantity + line.Delta), ct);

            if (updated == 0)
            {
                await tx.RollbackAsync(ct);
                return await AlreadyApplied()
                    ? (MovementOutcome.AlreadyApplied, null)
                    : (MovementOutcome.Conflict, $"Unknown product or insufficient stock: {line.ProductId}");
            }

            db.Movements.Add(new Movement
            {
                Reference = request.Reference, ProductId = line.ProductId, Delta = line.Delta
            });
        }

        try
        {
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync(ct);
            if (await AlreadyApplied()) return (MovementOutcome.AlreadyApplied, null);
            throw;
        }
        return (MovementOutcome.Applied, null);
    }
}
