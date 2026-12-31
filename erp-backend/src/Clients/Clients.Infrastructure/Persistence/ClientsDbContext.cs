using Erp.Clients.Application.Interfaces;
using Erp.Clients.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Erp.Clients.Infrastructure.Persistence;

public class ClientsDbContext(DbContextOptions<ClientsDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Client> Clients => Set<Client>();
}
