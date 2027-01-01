using Erp.Sales.Application.Interfaces;
using Erp.Sales.Domain.Entities;
using Erp.Sales.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Erp.Sales.Infrastructure.Repositories;

public sealed class SaleRepository(SalesDbContext db) : ISaleRepository
{
    public Task<List<Sale>> ListAsync(CancellationToken ct) =>
        db.Sales.Include(s => s.Lines).OrderByDescending(s => s.CreatedAt).ToListAsync(ct);

    public Task<Sale?> FindAsync(Guid id, CancellationToken ct) =>
        db.Sales.Include(s => s.Lines).FirstOrDefaultAsync(s => s.Id == id, ct);

    public void Add(Sale sale) => db.Sales.Add(sale);

    public void SoftDelete(Sale sale)
    {
        sale.IsActive = false;
        foreach (var line in sale.Lines)
            line.IsActive = false;
    }
}
