using Erp.Shared;
using Erp.Users.Application.Interfaces;
using Erp.Users.Application.Services;
using Erp.Users.Infrastructure;
using Erp.Users.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddErpAuth();
builder.AddServiceClient("keycloak", builder.Configuration["Services:KeycloakAdmin"]!);
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddControllers();

var app = builder.Build();

// Keycloak may still be starting when this service boots; retry instead of crashing.
for (var attempt = 1; ; attempt++)
{
    try
    {
        using var scope = app.Services.CreateScope();
        await UsersDbInitializer.InitializeAsync(
            scope.ServiceProvider.GetRequiredService<UsersDbContext>(),
            scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>(),
            builder.Configuration, CancellationToken.None);
        break;
    }
    catch (Exception ex) when (attempt < 10)
    {
        app.Logger.LogWarning(ex, "Users initialization failed (attempt {Attempt}), retrying in 3s", attempt);
        await Task.Delay(3000);
    }
}

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();