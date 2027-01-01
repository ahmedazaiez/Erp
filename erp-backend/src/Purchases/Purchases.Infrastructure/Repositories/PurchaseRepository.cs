using Erp.Purchases.Application.Interfaces;
using Erp.Purchases.Domain.Entities;
using Erp.Purchases.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Erp.Purchases.Infrastructure.Repositories;

public sealed class PurchaseRepository(PurchasesDbContext db) : IPurchaseRepository
{
    public Task<List<Purchase>> ListAsync(CancellationToken ct) =>
        db.Purchases.Include(p => p.Lines).OrderByDescending(p => p.CreatedAt).ToListAsync(ct);

    public Task<Purchase?> FindAsync(Guid id, CancellationToken ct) =>
        db.Purchases.Include(p => p.Lines).FirstOrDefaultAsync(p => p.Id == id, ct);

    public void Add(Purchase purchase) => db.Purchases.Add(purchase);

    public void SoftDelete(Purchase purchase)
    {
        purchase.IsActive = false;
        foreach (var line in purchase.Lines)
            line.IsActive = false;
    }
}
