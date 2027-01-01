using Erp.Sales.Application.Dtos;
using Erp.Sales.Domain.Entities;

namespace Erp.Sales.Application.Mappers;

public static class SaleMapper
{
    public static SaleDto ToDto(this Sale sale) =>
        new(sale.Id, sale.ClientId, sale.Status, sale.CreatedAt,
            sale.Lines.Where(line => line.IsActive).Select(line => line.ToDto()).ToList(), sale.Total);

    public static SaleLineDto ToDto(this SaleLine line) =>
        new(line.Id, line.ProductId, line.Quantity, line.UnitPrice);
}
