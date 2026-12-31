namespace Erp.Stock.Application.Enums;

public enum ProductDeleteOutcome
{
    Deleted,
    NotFound,
    HasStock,
    HasMovements
}