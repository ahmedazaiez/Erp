using Erp.Stock.Application.Dtos;
using Erp.Stock.Application.Enums;
using Erp.Stock.Application.Interfaces;
using Erp.Stock.Application.Mappers;

namespace Erp.Stock.Application.Services;

public sealed class ProductService(IProductRepository repository, IUnitOfWork unitOfWork) : IProductService
{
    public async Task<List<ProductDto>> ListAsync(CancellationToken ct) =>
        (await repository.ListAsync(ct)).Select(p => p.ToDto()).ToList();

    public async Task<ProductDto?> GetAsync(int id, CancellationToken ct) =>
        (await repository.FindAsync(id, ct))?.ToDto();

    public async Task<(ProductDto? Product, string? Error, bool Conflict)> CreateAsync(
        ProductInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Sku) || input.SalePrice < 0)
            return (null, "Name, SKU and a positive price are required.", false);
        if (await repository.SkuExistsAsync(input.Sku, ct))
            return (null, "SKU already exists.", true);

        // Quantity starts at 0 and only changes through stock movements.
        var product = input.ToEntity();
        repository.Add(product);
        await unitOfWork.SaveChangesAsync(ct);
        return (product.ToDto(), null, false);
    }

    public async Task<(ProductDto? Product, string? Error, bool Conflict)> UpdateAsync(
        int id, ProductInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Sku) || input.SalePrice < 0)
            return (null, "Name, SKU and a positive price are required.", false);
        if (await repository.FindAsync(id, ct) is not { } product)
            return (null, null, false);
        if (await repository.SkuExistsAsync(input.Sku, id, ct))
            return (null, "SKU already exists.", true);

        // Quantity is never edited directly: it only changes through stock movements.
        (product.Name, product.Sku, product.SalePrice) = (input.Name, input.Sku, input.SalePrice);
        await unitOfWork.SaveChangesAsync(ct);
        return (product.ToDto(), null, false);
    }

    public async Task<ProductDeleteOutcome> DeleteAsync(int id, CancellationToken ct)
    {
        if (await repository.FindAsync(id, ct) is not { } product) return ProductDeleteOutcome.NotFound;
        if (product.Quantity != 0) return ProductDeleteOutcome.HasStock;
        if (await repository.HasMovementsAsync(id, ct)) return ProductDeleteOutcome.HasMovements;

        repository.SoftDelete(product);
        await unitOfWork.SaveChangesAsync(ct);
        return ProductDeleteOutcome.Deleted;
    }
}
