using Erp.Stock.Domain.Entities;

namespace Erp.Stock.Application.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> ListAsync(CancellationToken ct);
    Task<Product?> FindAsync(int id, CancellationToken ct);
    Task<bool> SkuExistsAsync(string sku, CancellationToken ct);
    Task<bool> SkuExistsAsync(string sku, int excludeId, CancellationToken ct);
    Task<bool> HasMovementsAsync(int productId, CancellationToken ct);
    void Add(Product product);
    void SoftDelete(Product product);
}
