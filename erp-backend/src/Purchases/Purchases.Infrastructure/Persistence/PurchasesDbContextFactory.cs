using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Erp.Purchases.Infrastructure.Persistence;

/// <summary>Lets "dotnet ef" create migrations without running the API host.</summary>
public sealed class PurchasesDbContextFactory : IDesignTimeDbContextFactory<PurchasesDbContext>
{
    public PurchasesDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<PurchasesDbContext>()
            .UseNpgsql("Host=localhost;Database=purchases;Username=postgres;Password=postgres")
            .Options);
}
