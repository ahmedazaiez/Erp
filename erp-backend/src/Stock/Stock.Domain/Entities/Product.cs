namespace Erp.Stock.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal SalePrice { get; set; }
    public int Quantity { get; set; }
}
