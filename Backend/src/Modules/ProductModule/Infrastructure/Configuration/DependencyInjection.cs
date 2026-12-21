using BuildingBlocks.Infrastructure.Configrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Persistence.UnitOfWork;
using ProductModule.Infrastructure.Persistence;
using ProductModule.Infrastructure.Persistence.Repositories.BrandRepository;
using ProductModule.Infrastructure.Persistence.Repositories.CategoryRepository;
using ProductModule.Infrastructure.Persistence.Repositories.ProductRepository;
using ProductModule.Infrastructure.Persistence.Repositories.UnitOfMeasurementRepository;
using ProductModule.Infrastructure.Persistence.UnitOfWork;
using ProductModule.Infrastructure.Repositories.Persistence.BrandRepository;

namespace ProductModule.Infrastructure.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddProductInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = EnvironmentConfiguration.GetConnectionDbString(configuration);

        services.AddDbContext<ProductDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Inject Services
        services.AddScoped<ICommitChanges, CommitChanges>();
        
        services.AddScoped<IProductCommandRepository, ProductCommandRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        
        services.AddScoped<IBrandCommandRepository, BrandCommandRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        
        services.AddScoped<ICategoryCommandRepository, CategoryCommandRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        
        services.AddScoped<IUnitOfMeasurementCommandRepository, UnitOfMeasurementCommandRepository>();
        services.AddScoped<IUnitOfMeasurementRepository, UnitOfMeasurementRepository>();

        return services;
    }
}
