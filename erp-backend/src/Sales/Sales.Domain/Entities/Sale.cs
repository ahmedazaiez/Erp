using Erp.Sales.Domain.Enums;

namespace Erp.Sales.Domain.Entities;

public class Sale
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int ClientId { get; set; }
    public SaleStatus Status { get; set; } = SaleStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<SaleLine> Lines { get; set; } = [];
    public decimal Total => Lines.Sum(l => l.Quantity * l.UnitPrice);
}
