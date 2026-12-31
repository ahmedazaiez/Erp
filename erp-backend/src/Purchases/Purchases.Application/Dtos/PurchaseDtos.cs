using Erp.Purchases.Domain.Enums;

namespace Erp.Purchases.Application.Dtos;

public sealed record PurchaseInput(string Supplier, List<PurchaseLineInput> Lines);
public sealed record PurchaseLineInput(int ProductId, int Quantity, decimal UnitCost);
public sealed record PurchaseDto(Guid Id, string Supplier, PurchaseStatus Status, DateTime CreatedAt,
    List<PurchaseLineDto> Lines, decimal Total);
public sealed record PurchaseLineDto(int Id, int ProductId, int Quantity, decimal UnitCost);
