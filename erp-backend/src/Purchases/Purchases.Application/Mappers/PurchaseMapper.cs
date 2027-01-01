using Erp.Purchases.Application.Dtos;
using Erp.Purchases.Domain.Entities;

namespace Erp.Purchases.Application.Mappers;

public static class PurchaseMapper
{
    public static PurchaseDto ToDto(this Purchase purchase) =>
        new(purchase.Id, purchase.Supplier, purchase.Status, purchase.CreatedAt,
            purchase.Lines.Where(line => line.IsActive).Select(line => line.ToDto()).ToList(), purchase.Total);

    public static PurchaseLineDto ToDto(this PurchaseLine line) =>
        new(line.Id, line.ProductId, line.Quantity, line.UnitCost);
}
