using Erp.Shared;

namespace Erp.Sales.Domain.Entities;

public class SaleLine : BaseEntity
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
