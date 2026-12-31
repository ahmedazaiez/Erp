using Erp.Sales.Application.Dtos;
using Erp.Sales.Application.Enums;

namespace Erp.Sales.Application.Interfaces;

public interface ISaleService
{
    Task<List<SaleDto>> ListAsync(CancellationToken ct);
    Task<SaleDto?> GetAsync(Guid id, CancellationToken ct);
    Task<(SaleDto? Sale, string? Error)> CreateAsync(SaleInput input, CancellationToken ct);
    Task<(SaleDto? Sale, string? Error, SaleUpdateOutcome Outcome)> UpdateAsync(Guid id, SaleInput input, CancellationToken ct);
    Task<SaleDeleteOutcome> DeleteAsync(Guid id, CancellationToken ct);
    Task<(SaleDto? Sale, ConfirmOutcome Outcome)> ConfirmAsync(Guid id, CancellationToken ct);
    Task ApplyMovementResultAsync(string reference, bool success, CancellationToken ct);
}
