using Erp.Clients.Domain.Entities;

namespace Erp.Clients.Application.Interfaces;

public interface IClientRepository
{
    Task<List<Client>> ListAsync(CancellationToken ct);
    Task<Client?> FindAsync(int id, CancellationToken ct);
    void Add(Client client);
    void Remove(Client client);
}
