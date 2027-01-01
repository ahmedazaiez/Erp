using Erp.Purchases.Domain.Entities;

namespace Erp.Purchases.Application.Interfaces;

public interface IPurchaseRepository
{
    Task<List<Purchase>> ListAsync(CancellationToken ct);
    Task<Purchase?> FindAsync(Guid id, CancellationToken ct);
    void Add(Purchase purchase);
    void SoftDelete(Purchase purchase);
}
