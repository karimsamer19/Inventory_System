using DotNetEnv;
using ProductModule.Infrastructure;
using PurchaseModule.Infrastructure;
using SalesModule.Infrastructure;
using StockModule.Infrastructure;
using TransferModule.Infrastructure;
using UserModule.Infrastructure;
using WarehouseModule.Infrastructure;



Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddProductInfrastructure(builder.Configuration)
    .AddPurchaseInfrastructure(builder.Configuration)
    .AddSalesInfrastructure(builder.Configuration)
    .AddStockInfrastructure(builder.Configuration)
    .AddTransferInfrastructure(builder.Configuration)
    .AddUserInfrastructure(builder.Configuration)
    .AddWarehouseInfrastructure(builder.Configuration);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAuthentication();




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
