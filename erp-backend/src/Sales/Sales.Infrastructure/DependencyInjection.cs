using Erp.Sales.Application.Interfaces;
using Erp.Sales.Infrastructure.Http;
using Erp.Sales.Infrastructure.Messaging;
using Erp.Sales.Infrastructure.Persistence;
using Erp.Sales.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Sales.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpContextAccessor();
        services.AddDbContext<SalesDbContext>(o => o.UseNpgsql(config.GetConnectionString("Db")));
        services.AddScoped<ISaleRepository, SaleRepository>();
        services.AddScoped<IStockClient, StockClient>();
        services.AddScoped<IClientsClient, ClientsClient>();
        services.AddScoped<IStockMovementPublisher, OutboxStockMovementPublisher>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<SalesDbContext>());
        services.AddHostedService<OutboxProcessor>();
        return services;
    }
}
