using Erp.Shared;

namespace Erp.Purchases.Infrastructure.Persistence;

/// <summary>Transactional outbox: committed with the business change, dispatched by a worker.</summary>
public class OutboxMessage : BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string RoutingKey { get; set; } = "";
    public string Payload { get; set; } = "";
    public DateTime? ProcessedAt { get; set; }
}
