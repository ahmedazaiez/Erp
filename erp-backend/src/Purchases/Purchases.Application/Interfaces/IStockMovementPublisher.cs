using Erp.Purchases.Application.Dtos;

namespace Erp.Purchases.Application.Interfaces;

/// <summary>
/// Queues a movement for delivery to Stock. Implemented with a transactional outbox:
/// the message is persisted with the same SaveChanges as the status change.
/// </summary>
public interface IStockMovementPublisher
{
    Task EnqueueAsync(StockMovementRequest request, CancellationToken ct);
}
