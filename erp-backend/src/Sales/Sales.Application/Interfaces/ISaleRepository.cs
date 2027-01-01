using Erp.Sales.Domain.Entities;

namespace Erp.Sales.Application.Interfaces;

public interface ISaleRepository
{
    Task<List<Sale>> ListAsync(CancellationToken ct);
    Task<Sale?> FindAsync(Guid id, CancellationToken ct);
    void Add(Sale sale);
    void SoftDelete(Sale sale);
}
