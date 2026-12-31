using Erp.Clients.Application.Dtos;

namespace Erp.Clients.Application.Interfaces;

public interface IClientService
{
    Task<List<ClientDto>> ListAsync(CancellationToken ct);
    Task<ClientDto?> GetAsync(int id, CancellationToken ct);
    Task<(ClientDto? Client, string? Error)> CreateAsync(ClientInput input, CancellationToken ct);
    Task<(ClientDto? Client, string? Error)> UpdateAsync(int id, ClientInput input, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
