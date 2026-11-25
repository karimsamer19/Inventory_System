using Microsoft.Extensions.DependencyInjection;
namespace BuildingBlocks.Infrastructure.Persistence;

using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
public static class DependencyInjection
{
    public static IServiceCollection AddPostgresDbContext<TContext>(
        this IServiceCollection services,
        IConfiguration configuration)
        where TContext : DbContext
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<TContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }
}