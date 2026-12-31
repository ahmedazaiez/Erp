namespace Erp.Sales.Application.Interfaces;

public interface IClientsClient
{
    Task<bool> ExistsAsync(int clientId, CancellationToken ct);
}
