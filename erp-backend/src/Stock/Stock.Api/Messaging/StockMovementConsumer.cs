using System.Text.Json;
using Erp.Shared.Messaging;
using Erp.Stock.Application.Dtos;
using Erp.Stock.Application.Interfaces;
using Erp.Stock.Domain.Enums;

namespace Erp.Stock.Api.Messaging;

/// <summary>
/// Applies movements requested by Sales/Purchases, then publishes the outcome.
/// The movement is idempotent by reference, so redelivery after a crash is safe.
/// </summary>
public sealed class StockMovementConsumer(
    RabbitMqConnection connection,
    IServiceScopeFactory scopes,
    IEventPublisher publisher,
    ILogger<StockMovementConsumer> logger) : RabbitMqConsumer(connection, logger)
{
    protected override string Queue => ErpEvents.StockMovementsQueue;
    protected override string RoutingKey => ErpEvents.MovementRequestKey;

    protected override async Task HandleAsync(string json, CancellationToken ct)
    {
        var requested = JsonSerializer.Deserialize<StockMovementRequested>(json, JsonSerializerOptions.Web)
            ?? throw new JsonException("Empty movement request.");

        var request = new StockMovementRequest(requested.Reference,
            requested.Lines.Select(l => new StockMovementLineRequest(l.ProductId, l.Delta)).ToList());

        using var scope = scopes.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IStockMovementService>();
        var (outcome, error) = await service.ApplyAsync(request, ct);

        var success = outcome is MovementOutcome.Applied or MovementOutcome.AlreadyApplied;
        await publisher.PublishAsync(ErpEvents.MovementResultKey,
            new StockMovementResult(requested.Reference, success, success ? null : error), ct);
    }
}
