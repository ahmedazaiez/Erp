using Erp.Stock.Application.Interfaces;
using Erp.Stock.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Erp.Stock.Infrastructure.Persistence;

public class StockDbContext(DbContextOptions<StockDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Movement> Movements => Set<Movement>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
        model.Entity<Movement>().HasIndex(m => new { m.Reference, m.ProductId }).IsUnique();
    }
}
