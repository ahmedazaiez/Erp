using Erp.Shared;
using Erp.Shared.Messaging;
using Erp.Stock.Api.Messaging;
using Erp.Stock.Application.Interfaces;
using Erp.Stock.Application.Services;
using Erp.Stock.Infrastructure;
using Erp.Stock.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddErpAuth();
builder.Services.AddRabbitMq();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IStockMovementService, StockMovementService>();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddHostedService<StockMovementConsumer>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<StockDbContext>().Database.MigrateAsync();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
