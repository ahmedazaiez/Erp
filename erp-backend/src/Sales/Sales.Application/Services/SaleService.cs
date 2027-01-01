using Erp.Sales.Application.Dtos;
using Erp.Sales.Application.Enums;
using Erp.Sales.Application.Interfaces;
using Erp.Sales.Application.Mappers;
using Erp.Sales.Domain.Entities;
using Erp.Sales.Domain.Enums;

namespace Erp.Sales.Application.Services;

public sealed class SaleService(
    ISaleRepository repository,
    IUnitOfWork unitOfWork,
    IClientsClient clients,
    IStockClient stock,
    IStockMovementPublisher publisher) : ISaleService
{
    public async Task<List<SaleDto>> ListAsync(CancellationToken ct) =>
        (await repository.ListAsync(ct)).Select(s => s.ToDto()).ToList();

    public async Task<SaleDto?> GetAsync(Guid id, CancellationToken ct) =>
        (await repository.FindAsync(id, ct))?.ToDto();

    public async Task<(SaleDto? Sale, string? Error)> CreateAsync(SaleInput input, CancellationToken ct)
    {
        if (input.Lines is not { Count: > 0 } || input.Lines.Any(l => l.Quantity <= 0))
            return (null, "At least one line with a positive quantity is required.");

        if (!await clients.ExistsAsync(input.ClientId, ct))
            return (null, "Unknown client.");

        var sale = new Sale { ClientId = input.ClientId };
        foreach (var line in input.Lines)
        {
            // The price comes from the catalogue, never from the caller.
            var product = await stock.GetProductAsync(line.ProductId, ct);
            if (product is null)
                return (null, $"Unknown product: {line.ProductId}");

            sale.Lines.Add(new SaleLine
            {
                ProductId = line.ProductId, Quantity = line.Quantity, UnitPrice = product.SalePrice
            });
        }

        repository.Add(sale);
        await unitOfWork.SaveChangesAsync(ct);
        return (sale.ToDto(), null);
    }

    public async Task<(SaleDto? Sale, string? Error, SaleUpdateOutcome Outcome)> UpdateAsync(
        Guid id, SaleInput input, CancellationToken ct)
    {
        if (await repository.FindAsync(id, ct) is not { } sale)
            return (null, null, SaleUpdateOutcome.NotFound);
        if (sale.Status != SaleStatus.Draft)
            return (null, "Only draft sales can be edited.", SaleUpdateOutcome.NotDraft);
        if (input.Lines is not { Count: > 0 } || input.Lines.Any(l => l.Quantity <= 0))
            return (null, "At least one line with a positive quantity is required.", SaleUpdateOutcome.Invalid);
        if (!await clients.ExistsAsync(input.ClientId, ct))
            return (null, "Unknown client.", SaleUpdateOutcome.Invalid);

        var lines = new List<SaleLine>();
        foreach (var line in input.Lines)
        {
            // The price comes from the catalogue, never from the caller.
            var product = await stock.GetProductAsync(line.ProductId, ct);
            if (product is null)
                return (null, $"Unknown product: {line.ProductId}", SaleUpdateOutcome.Invalid);
            lines.Add(new SaleLine { ProductId = line.ProductId, Quantity = line.Quantity, UnitPrice = product.SalePrice });
        }

        sale.ClientId = input.ClientId;
        foreach (var existingLine in sale.Lines)
            existingLine.IsActive = false;
        sale.Lines.AddRange(lines);
        await unitOfWork.SaveChangesAsync(ct);
        return (sale.ToDto(), null, SaleUpdateOutcome.Updated);
    }

    public async Task<SaleDeleteOutcome> DeleteAsync(Guid id, CancellationToken ct)
    {
        if (await repository.FindAsync(id, ct) is not { } sale) return SaleDeleteOutcome.NotFound;
        if (sale.Status != SaleStatus.Draft) return SaleDeleteOutcome.NotDraft;

        repository.SoftDelete(sale);
        await unitOfWork.SaveChangesAsync(ct);
        return SaleDeleteOutcome.Deleted;
    }

    public async Task<(SaleDto? Sale, ConfirmOutcome Outcome)> ConfirmAsync(Guid id, CancellationToken ct)
    {
        var sale = await repository.FindAsync(id, ct);
        if (sale is null) return (null, ConfirmOutcome.NotFound);
        if (sale.Status == SaleStatus.Confirmed) return (sale.ToDto(), ConfirmOutcome.AlreadyConfirmed);
        if (sale.Status == SaleStatus.Confirming) return (sale.ToDto(), ConfirmOutcome.Accepted);

        // Status change and outbox message commit together; Stock applies the
        // reference exactly once, so retries and redelivery are safe.
        sale.Status = SaleStatus.Confirming;
        await publisher.EnqueueAsync(new StockMovementRequest($"SALE-{sale.Id}",
            sale.Lines.Where(line => line.IsActive)
                .Select(line => new StockMovementLineRequest(line.ProductId, -line.Quantity)).ToList()), ct);
        await unitOfWork.SaveChangesAsync(ct);
        return (sale.ToDto(), ConfirmOutcome.Accepted);
    }

    public async Task ApplyMovementResultAsync(string reference, bool success, CancellationToken ct)
    {
        if (!reference.StartsWith("SALE-") || !Guid.TryParse(reference["SALE-".Length..], out var id))
            return;

        var sale = await repository.FindAsync(id, ct);
        if (sale is null || sale.Status != SaleStatus.Confirming) return;

        // Rejected (e.g. insufficient stock): back to Draft so it can be retried.
        sale.Status = success ? SaleStatus.Confirmed : SaleStatus.Draft;
        await unitOfWork.SaveChangesAsync(ct);
    }
}
