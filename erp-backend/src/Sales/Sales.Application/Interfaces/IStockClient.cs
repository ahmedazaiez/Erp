using Erp.Sales.Application.Dtos;

namespace Erp.Sales.Application.Interfaces;

public interface IStockClient
{
    /// <summary>Null when the product does not exist; throws on transport failures.</summary>
    Task<ProductInfo?> GetProductAsync(int productId, CancellationToken ct);
}
