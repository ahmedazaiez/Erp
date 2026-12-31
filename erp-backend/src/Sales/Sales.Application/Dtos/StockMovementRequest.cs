namespace Erp.Sales.Application.Dtos;

public sealed record StockMovementRequest(string Reference, List<StockMovementLineRequest> Lines);
public sealed record StockMovementLineRequest(int ProductId, int Delta);
public sealed record ProductInfo(int Id, decimal SalePrice);
