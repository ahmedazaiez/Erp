using Erp.Purchases.Application.Interfaces;
using Erp.Purchases.Domain.Entities;
using Erp.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Erp.Purchases.Infrastructure.Persistence;

public class PurchasesDbContext(
    DbContextOptions<PurchasesDbContext> options,
    IHttpContextAccessor? httpContextAccessor = null) : AuditableDbContext(options, httpContextAccessor), IUnitOfWork
{
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<Purchase>().Property(p => p.Status).HasConversion<string>();
        model.Entity<OutboxMessage>().HasIndex(m => m.ProcessedAt);
    }
}
