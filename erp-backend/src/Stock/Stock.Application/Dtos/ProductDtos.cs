namespace Erp.Stock.Application.Dtos;

public sealed record ProductInput(string Name, string Sku, decimal SalePrice);
public sealed record ProductDto(int Id, string Name, string Sku, decimal SalePrice, int Quantity);
