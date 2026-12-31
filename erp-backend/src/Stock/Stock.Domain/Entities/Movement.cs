namespace Erp.Stock.Domain.Entities;

public class Movement
{
    public int Id { get; set; }
    public string Reference { get; set; } = "";
    public int ProductId { get; set; }
    public int Delta { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
