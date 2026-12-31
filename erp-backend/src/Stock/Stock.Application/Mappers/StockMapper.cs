using Erp.Stock.Application.Dtos;
using Erp.Stock.Domain.Entities;

namespace Erp.Stock.Application.Mappers;

public static class StockMapper
{
    public static ProductDto ToDto(this Product product) =>
        new(product.Id, product.Name, product.Sku, product.SalePrice, product.Quantity);

    public static Product ToEntity(this ProductInput input) =>
        new() { Name = input.Name, Sku = input.Sku, SalePrice = input.SalePrice };

    public static MovementDto ToDto(this Movement movement) =>
        new(movement.Id, movement.Reference, movement.ProductId, movement.Delta, movement.CreatedAt);
}
