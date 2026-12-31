using Erp.Purchases.Domain.Enums;

namespace Erp.Purchases.Domain.Entities;

public class Purchase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Supplier { get; set; } = "";
    public PurchaseStatus Status { get; set; } = PurchaseStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<PurchaseLine> Lines { get; set; } = [];
    public decimal Total => Lines.Sum(l => l.Quantity * l.UnitCost);
}
