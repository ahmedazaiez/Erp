using System.Text.Json.Serialization;
using Erp.Purchases.Api.Messaging;
using Erp.Purchases.Application.Interfaces;
using Erp.Purchases.Application.Services;
using Erp.Purchases.Infrastructure;
using Erp.Purchases.Infrastructure.Persistence;
using Erp.Shared;
using Erp.Shared.Messaging;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddErpAuth();
builder.Services.AddRabbitMq();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddHostedService<StockResultConsumer>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<PurchasesDbContext>().Database.MigrateAsync();

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
