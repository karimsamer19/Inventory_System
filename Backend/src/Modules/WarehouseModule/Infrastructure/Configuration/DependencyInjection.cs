using BuildingBlocks.Infrastructure.Configrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WarehouseModule.Application.Interfaces.Contracts;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Infrastructure.Persistence;
using WarehouseModule.Infrastructure.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.LocationRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.LocationTypeRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Infrastructure.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Infrastructure.Persistence.UnitOfWork;

namespace WarehouseModule.Infrastructure.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddWarehouseInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = EnvironmentConfiguration.GetConnectionDbString(configuration);

        services.AddDbContext<WarehouseDbContext>(options =>
            options.UseNpgsql(connectionString));


        // Inject Repository
        services.AddScoped<IWarehouseQueryRepository, WarehouseQueryRepository>();
        services.AddScoped<IWarehouseCommandRepository, WarehouseCommandRepository>();

        services.AddScoped<IEmployeeQueryRepository, EmployeeQueryRepository>();
        services.AddScoped<IEmployeeCommandRepository, EmployeeCommandRepository>();

        services.AddScoped<ILocationQueryRepository, LocationQueryRepository>();
        services.AddScoped<ILocationCommandRepository, LocationCommandRepository>();

        services.AddScoped<ILocationTypeQueryRepository, LocationTypeQueryRepository>();
        services.AddScoped<ILocationTypeCommandRepository, LocationTypeCommandRepository>();

        services.AddScoped<IPositionQueryRepository, PositionQueryRepository>();
        services.AddScoped<IPositionCommandRepository, PositionCommandRepository>();

        services.AddScoped<ICommitChanges, CommitChanges>();

        // todo we will change it when we strat stock module
        services.AddScoped<ILocationStockChecker, TemporaryLocationStockChecker>();

        return services;
    }
}
