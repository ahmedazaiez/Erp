namespace Erp.Purchases.Application.Dtos;

public sealed record StockMovementRequest(string Reference, List<StockMovementLineRequest> Lines);
public sealed record StockMovementLineRequest(int ProductId, int Delta);
