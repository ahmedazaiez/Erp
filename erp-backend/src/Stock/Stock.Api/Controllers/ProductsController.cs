using Erp.Stock.Application.Dtos;
using Erp.Stock.Application.Enums;
using Erp.Stock.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Erp.Stock.Api.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
public sealed class ProductsController(IProductService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> List(CancellationToken ct) =>
        await service.ListAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> Get(int id, CancellationToken ct) =>
        await service.GetAsync(id, ct) is { } product ? Ok(product) : NotFound();

    [HttpPost]
    [Authorize(Roles = "admin,stock")]
    public async Task<IActionResult> Create(ProductInput input, CancellationToken ct)
    {
        var (product, error, conflict) = await service.CreateAsync(input, ct);
        if (error is not null) return conflict ? Conflict(new { error }) : BadRequest(new { error });
        return Created($"/api/products/{product!.Id}", product);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "admin,stock")]
    public async Task<IActionResult> Update(int id, ProductInput input, CancellationToken ct)
    {
        var (product, error, conflict) = await service.UpdateAsync(id, input, ct);
        if (error is not null) return conflict ? Conflict(new { error }) : BadRequest(new { error });
        return product is null ? NotFound() : Ok(product);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "admin,stock")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var outcome = await service.DeleteAsync(id, ct);
        return outcome switch
        {
            ProductDeleteOutcome.Deleted => NoContent(),
            ProductDeleteOutcome.NotFound => NotFound(),
            ProductDeleteOutcome.HasStock => Conflict(new { error = "Cannot delete a product that still has stock. Adjust quantity through movements first." }),
            _ => Conflict(new { error = "Cannot delete a product with movement history." })
        };
    }
}
