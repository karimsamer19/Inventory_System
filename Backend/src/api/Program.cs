using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Infrastructure.Configrations;
using api.Configurations;
using ProductModule.Infrastructure.Configuration;
using PurchaseModule.Infrastructure;
using SalesModule.Infrastructure;
using StockModule.Infrastructure;
using TransferModule.Infrastructure;
using UserModule.Infrastructure;
using UserModule.Application;
using api.Extensions;
using ProductModule.Application.Configuration;
using UserModule.Application.Interfaces.Identity;
using WarehouseModule.Infrastructure.Configuration;
using WarehouseModule.Application.Configuration;

// Load environment variables from the .env file
EnvironmentConfiguration.LoadEnvVariables();

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Add User Module services to the container.
builder.Services.AddUserApplication();
builder.Services.AddUserInfrastructure(builder.Configuration);

// Add Product Module services to the container.
builder.Services.AddProductApplication();
builder.Services.AddProductInfrastructure(builder.Configuration);

// Add Warehouse Module Services to the container
builder.Services.AddWarehouseApplication();
builder.Services.AddWarehouseInfrastructure(builder.Configuration);

// Add Stock Module Services to the container
builder.Services.AddStockInfrastructure(builder.Configuration);

// Add Purchase Module Services to the container
builder.Services.AddPurchaseInfrastructure(builder.Configuration);

// Add Sales Module Services to the container
builder.Services.AddSalesInfrastructure(builder.Configuration);

// Add Transfer Module Services to the container
builder.Services.AddTransferInfrastructure(builder.Configuration);

// Register Mediator once at the composition root so SourceGenerator discovers all module handlers
builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddAuthentication();

// Jwt Berear Configurations
builder.Services.AddCustomJwtAuth(builder.Configuration);

// Add Custom Authroization Service
builder.Services.AddCustomAuthorization();


// Add API Services 
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
