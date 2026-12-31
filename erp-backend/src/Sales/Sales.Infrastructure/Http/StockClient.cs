using System.Net;
using System.Net.Http.Json;
using Erp.Sales.Application.Dtos;
using Erp.Sales.Application.Interfaces;

namespace Erp.Sales.Infrastructure.Http;

public sealed class StockClient(IHttpClientFactory http) : IStockClient
{
    public async Task<ProductInfo?> GetProductAsync(int productId, CancellationToken ct)
    {
        var response = await http.CreateClient("stock").GetAsync($"/api/products/{productId}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();

        var product = await response.Content.ReadFromJsonAsync<ProductResponse>(ct);
        return product is null ? null : new ProductInfo(product.Id, product.SalePrice);
    }

    private sealed record ProductResponse(int Id, decimal SalePrice);
}
