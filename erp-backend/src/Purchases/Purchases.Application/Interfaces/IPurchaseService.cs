using Erp.Purchases.Application.Dtos;
using Erp.Purchases.Application.Enums;

namespace Erp.Purchases.Application.Interfaces;

public interface IPurchaseService
{
    Task<List<PurchaseDto>> ListAsync(CancellationToken ct);
    Task<PurchaseDto?> GetAsync(Guid id, CancellationToken ct);
    Task<(PurchaseDto? Purchase, string? Error)> CreateAsync(PurchaseInput input, CancellationToken ct);
    Task<(PurchaseDto? Purchase, string? Error, PurchaseUpdateOutcome Outcome)> UpdateAsync(Guid id, PurchaseInput input, CancellationToken ct);
    Task<PurchaseDeleteOutcome> DeleteAsync(Guid id, CancellationToken ct);
    Task<(PurchaseDto? Purchase, ReceiveOutcome Outcome)> ReceiveAsync(Guid id, CancellationToken ct);
    Task ApplyMovementResultAsync(string reference, bool success, CancellationToken ct);
}
