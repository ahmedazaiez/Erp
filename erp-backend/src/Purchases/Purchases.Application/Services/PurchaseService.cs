using Erp.Purchases.Application.Dtos;
using Erp.Purchases.Application.Enums;
using Erp.Purchases.Application.Interfaces;
using Erp.Purchases.Application.Mappers;
using Erp.Purchases.Domain.Entities;
using Erp.Purchases.Domain.Enums;

namespace Erp.Purchases.Application.Services;

public sealed class PurchaseService(
    IPurchaseRepository repository,
    IUnitOfWork unitOfWork,
    IStockMovementPublisher publisher) : IPurchaseService
{
    public async Task<List<PurchaseDto>> ListAsync(CancellationToken ct) =>
        (await repository.ListAsync(ct)).Select(p => p.ToDto()).ToList();

    public async Task<PurchaseDto?> GetAsync(Guid id, CancellationToken ct) =>
        (await repository.FindAsync(id, ct))?.ToDto();

    public async Task<(PurchaseDto? Purchase, string? Error)> CreateAsync(PurchaseInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Supplier) || input.Lines is not { Count: > 0 }
            || input.Lines.Any(l => l.Quantity <= 0 || l.UnitCost < 0))
            return (null, "Supplier and valid lines are required.");

        var purchase = new Purchase
        {
            Supplier = input.Supplier,
            Lines = input.Lines.Select(l => new PurchaseLine
            {
                ProductId = l.ProductId, Quantity = l.Quantity, UnitCost = l.UnitCost
            }).ToList()
        };
        repository.Add(purchase);
        await unitOfWork.SaveChangesAsync(ct);
        return (purchase.ToDto(), null);
    }

    public async Task<(PurchaseDto? Purchase, string? Error, PurchaseUpdateOutcome Outcome)> UpdateAsync(
        Guid id, PurchaseInput input, CancellationToken ct)
    {
        if (await repository.FindAsync(id, ct) is not { } purchase)
            return (null, null, PurchaseUpdateOutcome.NotFound);
        if (purchase.Status != PurchaseStatus.Draft)
            return (null, "Only draft purchases can be edited.", PurchaseUpdateOutcome.NotDraft);
        if (string.IsNullOrWhiteSpace(input.Supplier) || input.Lines is not { Count: > 0 }
            || input.Lines.Any(l => l.Quantity <= 0 || l.UnitCost < 0))
            return (null, "Supplier and valid lines are required.", PurchaseUpdateOutcome.Invalid);

        purchase.Supplier = input.Supplier;
        foreach (var existingLine in purchase.Lines)
            existingLine.IsActive = false;
        purchase.Lines.AddRange(input.Lines.Select(l => new PurchaseLine
        {
            ProductId = l.ProductId, Quantity = l.Quantity, UnitCost = l.UnitCost
        }));
        await unitOfWork.SaveChangesAsync(ct);
        return (purchase.ToDto(), null, PurchaseUpdateOutcome.Updated);
    }

    public async Task<PurchaseDeleteOutcome> DeleteAsync(Guid id, CancellationToken ct)
    {
        if (await repository.FindAsync(id, ct) is not { } purchase) return PurchaseDeleteOutcome.NotFound;
        if (purchase.Status != PurchaseStatus.Draft) return PurchaseDeleteOutcome.NotDraft;

        repository.SoftDelete(purchase);
        await unitOfWork.SaveChangesAsync(ct);
        return PurchaseDeleteOutcome.Deleted;
    }

    public async Task<(PurchaseDto? Purchase, ReceiveOutcome Outcome)> ReceiveAsync(Guid id, CancellationToken ct)
    {
        var purchase = await repository.FindAsync(id, ct);
        if (purchase is null) return (null, ReceiveOutcome.NotFound);
        if (purchase.Status == PurchaseStatus.Received) return (purchase.ToDto(), ReceiveOutcome.AlreadyReceived);
        if (purchase.Status == PurchaseStatus.Receiving) return (purchase.ToDto(), ReceiveOutcome.Accepted);

        // Receiving the goods is what increases stock. Status change and outbox
        // message commit together; Stock applies the reference exactly once.
        purchase.Status = PurchaseStatus.Receiving;
        await publisher.EnqueueAsync(new StockMovementRequest($"PURCHASE-{purchase.Id}",
            purchase.Lines.Where(line => line.IsActive)
                .Select(line => new StockMovementLineRequest(line.ProductId, line.Quantity)).ToList()), ct);
        await unitOfWork.SaveChangesAsync(ct);
        return (purchase.ToDto(), ReceiveOutcome.Accepted);
    }

    public async Task ApplyMovementResultAsync(string reference, bool success, CancellationToken ct)
    {
        if (!reference.StartsWith("PURCHASE-") || !Guid.TryParse(reference["PURCHASE-".Length..], out var id))
            return;

        var purchase = await repository.FindAsync(id, ct);
        if (purchase is null || purchase.Status != PurchaseStatus.Receiving) return;

        // Rejected (e.g. unknown product): back to Draft so it can be fixed and retried.
        purchase.Status = success ? PurchaseStatus.Received : PurchaseStatus.Draft;
        await unitOfWork.SaveChangesAsync(ct);
    }
}
