using BuildingBlocks.Infrastructure.Configrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductModule.Application.Persistence.UnitOfWork;
using ProductModule.Infrastructure.Persistence;
using ProductModule.Infrastructure.Persistence.UnitOfWork;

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

        return services;
    }
}
