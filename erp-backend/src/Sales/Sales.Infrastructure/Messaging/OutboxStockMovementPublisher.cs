using System.Text.Json;
using Erp.Sales.Application.Dtos;
using Erp.Sales.Application.Interfaces;
using Erp.Sales.Infrastructure.Persistence;
using Erp.Shared.Messaging;

namespace Erp.Sales.Infrastructure.Messaging;

public sealed class OutboxStockMovementPublisher(SalesDbContext db) : IStockMovementPublisher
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
