using Erp.Purchases.Infrastructure.Persistence;
using Erp.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Erp.Purchases.Infrastructure.Messaging;

/// <summary>
/// Dispatches outbox messages at least once: publish, then mark processed.
/// A crash in between causes a duplicate, which Stock deduplicates by reference.
/// </summary>
public sealed class OutboxProcessor(
    IServiceScopeFactory scopes,
    IEventPublisher publisher,
    ILogger<OutboxProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                using var scope = scopes.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<PurchasesDbContext>();
                var pending = await db.OutboxMessages
                    .Where(m => m.ProcessedAt == null)
                    .OrderBy(m => m.CreatedAt)
                    .Take(20)
                    .ToListAsync(ct);

                foreach (var message in pending)
                {
                    await publisher.PublishJsonAsync(message.RoutingKey, message.Payload, ct);
                    message.ProcessedAt = DateTime.UtcNow;
                    await db.SaveChangesAsync(ct);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Outbox dispatch failed, retrying");
            }

            try { await Task.Delay(1000, ct); }
            catch (OperationCanceledException) { break; }
        }
    }
}
