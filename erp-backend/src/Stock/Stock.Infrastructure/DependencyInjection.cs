using Erp.Stock.Application.Interfaces;
using Erp.Stock.Infrastructure.Persistence;
using Erp.Stock.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Stock.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpContextAccessor();
        services.AddDbContext<StockDbContext>(o => o.UseNpgsql(config.GetConnectionString("Db")));
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IMovementRepository, MovementRepository>();
        services.AddScoped<IStockMovementApplier, StockMovementApplier>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<StockDbContext>());
        return services;
    }
}
