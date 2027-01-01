using Erp.Shared;

namespace Erp.Purchases.Domain.Entities;

public class PurchaseLine : BaseEntity
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
}
