using Erp.Clients.Application.Interfaces;
using Erp.Clients.Domain.Entities;
using Erp.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Erp.Clients.Infrastructure.Persistence;

public class ClientsDbContext(
    DbContextOptions<ClientsDbContext> options,
    IHttpContextAccessor? httpContextAccessor = null) : AuditableDbContext(options, httpContextAccessor), IUnitOfWork
{
    public DbSet<Client> Clients => Set<Client>();
}
