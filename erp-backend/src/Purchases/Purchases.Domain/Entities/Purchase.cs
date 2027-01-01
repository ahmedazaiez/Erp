using Erp.Purchases.Domain.Enums;
using Erp.Shared;

namespace Erp.Purchases.Domain.Entities;

public class Purchase : BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Supplier { get; set; } = "";
    public PurchaseStatus Status { get; set; } = PurchaseStatus.Draft;
    public List<PurchaseLine> Lines { get; set; } = [];
    public decimal Total => Lines.Where(line => line.IsActive).Sum(line => line.Quantity * line.UnitCost);
}
