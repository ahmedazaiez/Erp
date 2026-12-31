using Erp.Clients.Application.Interfaces;
using Erp.Clients.Domain.Entities;
using Erp.Clients.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Erp.Clients.Infrastructure.Repositories;

public sealed class ClientRepository(ClientsDbContext db) : IClientRepository
{
    public Task<List<Client>> ListAsync(CancellationToken ct) =>
        db.Clients.OrderBy(c => c.Name).ToListAsync(ct);

    public Task<Client?> FindAsync(int id, CancellationToken ct) =>
        db.Clients.FindAsync([id], ct).AsTask();

    public void Add(Client client) => db.Clients.Add(client);

    public void Remove(Client client) => db.Clients.Remove(client);
}
