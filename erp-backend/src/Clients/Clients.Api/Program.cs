using Erp.Clients.Application.Interfaces;
using Erp.Clients.Application.Services;
using Erp.Clients.Infrastructure;
using Erp.Clients.Infrastructure.Persistence;
using Erp.Shared;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddErpAuth();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<ClientsDbContext>().Database.MigrateAsync();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
