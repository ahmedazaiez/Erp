namespace Erp.Shared.Messaging;

/// <summary>Wire contracts and topology shared by all services.</summary>
public static class ErpEvents
{
    public const string Exchange = "erp.events";
    public const string DeadLetterExchange = "erp.events.dlx";

    public const string MovementRequestKey = "stock.movement.request";
    public const string MovementResultKey = "stock.movement.result";

    public const string StockMovementsQueue = "stock.movements";
    public const string SalesResultsQueue = "sales.stock.results";
    public const string PurchasesResultsQueue = "purchases.stock.results";
}

public sealed record StockMovementRequested(string Reference, List<StockMovementLine> Lines);
public sealed record StockMovementLine(int ProductId, int Delta);
public sealed record StockMovementResult(string Reference, bool Success, string? Error);
