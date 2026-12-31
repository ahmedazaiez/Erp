using Erp.Sales.Domain.Enums;

namespace Erp.Sales.Application.Dtos;

public sealed record SaleInput(int ClientId, List<SaleLineInput> Lines);
public sealed record SaleLineInput(int ProductId, int Quantity);
public sealed record SaleDto(Guid Id, int ClientId, SaleStatus Status, DateTime CreatedAt,
    List<SaleLineDto> Lines, decimal Total);
public sealed record SaleLineDto(int Id, int ProductId, int Quantity, decimal UnitPrice);
