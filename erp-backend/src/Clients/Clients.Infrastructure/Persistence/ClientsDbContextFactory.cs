using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Erp.Clients.Infrastructure.Persistence;

/// <summary>Lets "dotnet ef" create migrations without running the API host.</summary>
public sealed class ClientsDbContextFactory : IDesignTimeDbContextFactory<ClientsDbContext>
{
    public ClientsDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<ClientsDbContext>()
            .UseNpgsql("Host=localhost;Database=clients;Username=postgres;Password=postgres")
            .Options);
}
