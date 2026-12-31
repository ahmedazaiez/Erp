using Erp.Stock.Application.Interfaces;
using Erp.Stock.Domain.Entities;
using Erp.Stock.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Erp.Stock.Infrastructure.Repositories;

public sealed class MovementRepository(StockDbContext db) : IMovementRepository
{
    public Task<List<Movement>> ListRecentAsync(CancellationToken ct) =>
        db.Movements.OrderByDescending(m => m.CreatedAt).Take(100).ToListAsync(ct);
}
