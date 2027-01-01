using Erp.Purchases.Application.Interfaces;
using Erp.Purchases.Infrastructure.Messaging;
using Erp.Purchases.Infrastructure.Persistence;
using Erp.Purchases.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Purchases.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpContextAccessor();
        services.AddDbContext<PurchasesDbContext>(o => o.UseNpgsql(config.GetConnectionString("Db")));
        services.AddScoped<IPurchaseRepository, PurchaseRepository>();
        services.AddScoped<IStockMovementPublisher, OutboxStockMovementPublisher>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PurchasesDbContext>());
        services.AddHostedService<OutboxProcessor>();
        return services;
    }
}
