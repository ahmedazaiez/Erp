using Erp.Stock.Domain.Entities;

namespace Erp.Stock.Application.Interfaces;

public interface IMovementRepository
{
    Task<List<Movement>> ListRecentAsync(CancellationToken ct);
}
