using Erp.Sales.Application.Interfaces;
using Erp.Sales.Domain.Entities;
using Erp.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Erp.Sales.Infrastructure.Persistence;

public class SalesDbContext(
    DbContextOptions<SalesDbContext> options,
    IHttpContextAccessor? httpContextAccessor = null) : AuditableDbContext(options, httpContextAccessor), IUnitOfWork
{
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<Sale>().Property(s => s.Status).HasConversion<string>();
        model.Entity<OutboxMessage>().HasIndex(m => m.ProcessedAt);
    }
}
