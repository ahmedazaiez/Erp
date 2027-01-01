using Erp.Stock.Application.Interfaces;
using Erp.Stock.Domain.Entities;
using Erp.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Erp.Stock.Infrastructure.Persistence;

public class StockDbContext(
    DbContextOptions<StockDbContext> options,
    IHttpContextAccessor? httpContextAccessor = null) : AuditableDbContext(options, httpContextAccessor), IUnitOfWork
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Movement> Movements => Set<Movement>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);
        model.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
        model.Entity<Movement>().HasIndex(m => new { m.Reference, m.ProductId }).IsUnique();
    }
}
