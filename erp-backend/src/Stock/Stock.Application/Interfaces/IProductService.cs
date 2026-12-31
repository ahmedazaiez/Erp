using Erp.Stock.Application.Dtos;
using Erp.Stock.Application.Enums;

namespace Erp.Stock.Application.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> ListAsync(CancellationToken ct);
    Task<ProductDto?> GetAsync(int id, CancellationToken ct);
    Task<(ProductDto? Product, string? Error, bool Conflict)> CreateAsync(ProductInput input, CancellationToken ct);
    Task<(ProductDto? Product, string? Error, bool Conflict)> UpdateAsync(int id, ProductInput input, CancellationToken ct);
    Task<ProductDeleteOutcome> DeleteAsync(int id, CancellationToken ct);
}
