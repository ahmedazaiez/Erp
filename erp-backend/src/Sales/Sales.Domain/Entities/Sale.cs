using Erp.Sales.Domain.Enums;
using Erp.Shared;

namespace Erp.Sales.Domain.Entities;

public class Sale : BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int ClientId { get; set; }
    public SaleStatus Status { get; set; } = SaleStatus.Draft;
    public List<SaleLine> Lines { get; set; } = [];
    public decimal Total => Lines.Where(line => line.IsActive).Sum(line => line.Quantity * line.UnitPrice);
}
