namespace Erp.Stock.Application.Dtos;

public sealed record StockMovementRequest(string Reference, List<StockMovementLineRequest> Lines);
public sealed record StockMovementLineRequest(int ProductId, int Delta);
public sealed record MovementDto(int Id, string Reference, int ProductId, int Delta, DateTime CreatedAt);
