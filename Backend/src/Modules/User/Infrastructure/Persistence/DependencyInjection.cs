using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

namespace User.Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddUserDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection");

        // services.AddDbContext<UserDbContext>(options =>
        //     options.UseNpgsql(connectionString));

        return services;
    }
}