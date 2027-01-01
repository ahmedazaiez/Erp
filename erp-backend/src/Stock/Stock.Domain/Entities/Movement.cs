using Erp.Shared;

namespace Erp.Stock.Domain.Entities;

public class Movement : BaseEntity
{
    public int Id { get; set; }
    public string Reference { get; set; } = "";
    public int ProductId { get; set; }
    public int Delta { get; set; }
}
