using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Erp.Stock.Infrastructure.Persistence;

/// <summary>Lets "dotnet ef" create migrations without running the API host.</summary>
public sealed class StockDbContextFactory : IDesignTimeDbContextFactory<StockDbContext>
{
    public StockDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<StockDbContext>()
            .UseNpgsql("Host=localhost;Database=stock;Username=postgres;Password=postgres")
            .Options);
}
