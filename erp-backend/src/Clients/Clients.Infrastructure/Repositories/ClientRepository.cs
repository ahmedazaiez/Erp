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
        db.Clients.FirstOrDefaultAsync(client => client.Id == id, ct);

    public void Add(Client client) => db.Clients.Add(client);

    public void SoftDelete(Client client) => client.IsActive = false;
}
