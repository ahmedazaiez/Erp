using Erp.Clients.Application.Dtos;
using Erp.Clients.Application.Interfaces;
using Erp.Clients.Application.Mappers;

namespace Erp.Clients.Application.Services;

public sealed class ClientService(IClientRepository repository, IUnitOfWork unitOfWork) : IClientService
{
    public async Task<List<ClientDto>> ListAsync(CancellationToken ct) =>
        (await repository.ListAsync(ct)).Select(c => c.ToDto()).ToList();

    public async Task<ClientDto?> GetAsync(int id, CancellationToken ct) =>
        (await repository.FindAsync(id, ct))?.ToDto();

    public async Task<(ClientDto? Client, string? Error)> CreateAsync(ClientInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            return (null, "Name is required.");

        var client = input.ToEntity();
        repository.Add(client);
        await unitOfWork.SaveChangesAsync(ct);
        return (client.ToDto(), null);
    }

    public async Task<(ClientDto? Client, string? Error)> UpdateAsync(int id, ClientInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            return (null, "Name is required.");
        if (await repository.FindAsync(id, ct) is not { } client)
            return (null, null);

        (client.Name, client.Email, client.Phone) = (input.Name, input.Email, input.Phone);
        await unitOfWork.SaveChangesAsync(ct);
        return (client.ToDto(), null);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        if (await repository.FindAsync(id, ct) is not { } client) return false;
        repository.SoftDelete(client);
        await unitOfWork.SaveChangesAsync(ct);
        return true;
    }
}
