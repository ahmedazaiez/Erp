using Erp.Stock.Application.Interfaces;
using Erp.Stock.Domain.Entities;
using Erp.Stock.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Erp.Stock.Infrastructure.Repositories;

public sealed class ProductRepository(StockDbContext db) : IProductRepository
{
    public Task<List<Product>> ListAsync(CancellationToken ct) =>
        db.Products.OrderBy(p => p.Name).ToListAsync(ct);

    public Task<Product?> FindAsync(int id, CancellationToken ct) =>
        db.Products.FirstOrDefaultAsync(product => product.Id == id, ct);

    public Task<bool> SkuExistsAsync(string sku, CancellationToken ct) =>
        db.Products.IgnoreQueryFilters().AnyAsync(p => p.Sku == sku, ct);

    public Task<bool> SkuExistsAsync(string sku, int excludeId, CancellationToken ct) =>
        db.Products.IgnoreQueryFilters().AnyAsync(p => p.Sku == sku && p.Id != excludeId, ct);

    public Task<bool> HasMovementsAsync(int productId, CancellationToken ct) =>
        db.Movements.AnyAsync(m => m.ProductId == productId, ct);

    public void Add(Product product) => db.Products.Add(product);

    public void SoftDelete(Product product) => product.IsActive = false;
}
