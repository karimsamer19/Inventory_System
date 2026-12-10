using BuildingBlocks.Infrastructure.Configrations;
using api.Configurations;
using ProductModule.Infrastructure;
using PurchaseModule.Infrastructure;
using SalesModule.Infrastructure;
using StockModule.Infrastructure;
using TransferModule.Infrastructure;
using UserModule.Infrastructure;
using WarehouseModule.Infrastructure;
using UserModule.Application;
using api.Extensions;

// Load environment variables from the .env file
EnvironmentConfiguration.LoadEnvVariables();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddUserApplication();

builder.Services
    .AddProductInfrastructure(builder.Configuration)
    .AddPurchaseInfrastructure(builder.Configuration)
    .AddSalesInfrastructure(builder.Configuration)
    .AddStockInfrastructure(builder.Configuration)
    .AddTransferInfrastructure(builder.Configuration)
    .AddUserInfrastructure(builder.Configuration)
    .AddWarehouseInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddAuthentication();

// Jwt Berear Configurations
builder.Services.AddCustomJwtAuth(builder.Configuration);

// Add Custom Authroization Service
builder.Services.AddCustomAuthorization();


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
