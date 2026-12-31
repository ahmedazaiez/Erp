using System.Text.Json.Serialization;
using Erp.Sales.Api.Messaging;
using Erp.Sales.Application.Interfaces;
using Erp.Sales.Application.Services;
using Erp.Sales.Infrastructure;
using Erp.Sales.Infrastructure.Persistence;
using Erp.Shared;
using Erp.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddErpAuth();
builder.AddServiceClient("stock", builder.Configuration["Services:Stock"]!);
builder.AddServiceClient("clients", builder.Configuration["Services:Clients"]!);
builder.Services.AddRabbitMq();
builder.Services.AddScoped<ISaleService, SaleService>();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddHostedService<StockResultConsumer>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<SalesDbContext>().Database.MigrateAsync();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
