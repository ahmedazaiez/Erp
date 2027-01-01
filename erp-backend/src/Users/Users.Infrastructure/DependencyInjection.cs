using Erp.Users.Application.Interfaces;
using Erp.Users.Infrastructure.Keycloak;
using Erp.Users.Infrastructure.Persistence;
using Erp.Users.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Erp.Users.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddHttpContextAccessor();
        services.AddDbContext<UsersDbContext>(o => o.UseNpgsql(config.GetConnectionString("Db")));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UsersDbContext>());
        services.AddScoped<IKeycloakAdminClient, KeycloakAdminClient>();
        services.AddSingleton<IKeycloakTokenClient, KeycloakTokenClient>();
        return services;
    }
}