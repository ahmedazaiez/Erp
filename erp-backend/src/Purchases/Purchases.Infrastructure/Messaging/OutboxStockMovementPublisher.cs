using System.Text.Json;
using Erp.Purchases.Application.Dtos;
using Erp.Purchases.Application.Interfaces;
using Erp.Purchases.Infrastructure.Persistence;
using Erp.Shared.Messaging;

namespace Erp.Purchases.Infrastructure.Messaging;

public sealed class OutboxStockMovementPublisher(PurchasesDbContext db) : IStockMovementPublisher
{
    public Task EnqueueAsync(StockMovementRequest request, CancellationToken ct)
    {
        var wire = new StockMovementRequested(request.Reference,
            request.Lines.Select(l => new StockMovementLine(l.ProductId, l.Delta)).ToList());

        db.OutboxMessages.Add(new OutboxMessage
        {
            RoutingKey = ErpEvents.MovementRequestKey,
            Payload = JsonSerializer.Serialize(wire, JsonSerializerOptions.Web)
        });
        return Task.CompletedTask;
    }
}
