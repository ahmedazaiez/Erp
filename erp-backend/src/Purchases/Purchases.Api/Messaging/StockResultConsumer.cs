using System.Text.Json;
using Erp.Purchases.Application.Interfaces;
using Erp.Shared.Messaging;

namespace Erp.Purchases.Api.Messaging;

public sealed class StockResultConsumer(
    RabbitMqConnection connection,
    IServiceScopeFactory scopes,
    ILogger<StockResultConsumer> logger) : RabbitMqConsumer(connection, logger)
{
    protected override string Queue => ErpEvents.PurchasesResultsQueue;
    protected override string RoutingKey => ErpEvents.MovementResultKey;

    protected override async Task HandleAsync(string json, CancellationToken ct)
    {
        var result = JsonSerializer.Deserialize<StockMovementResult>(json, JsonSerializerOptions.Web)
            ?? throw new JsonException("Empty movement result.");
        if (!result.Reference.StartsWith("PURCHASE-")) return;

        using var scope = scopes.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IPurchaseService>();
        await service.ApplyMovementResultAsync(result.Reference, result.Success, ct);
    }
}
