using Erp.Purchases.Application.Interfaces;
using Erp.Purchases.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Erp.Purchases.Infrastructure.Persistence;

public class PurchasesDbContext(DbContextOptions<PurchasesDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Purchase>().Property(p => p.Status).HasConversion<string>();
        model.Entity<OutboxMessage>().HasIndex(m => m.ProcessedAt);
    }
}
