using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using UserModule.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.Configrations;
using UserModule.Application.Interfaces.Identity;
using UserModule.Infrastructure.Identity;
using UserModule.Infrastructure.Repositories;
using UserModule.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddUserInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = EnvironmentConfiguration.GetConnectionDbString(configuration);

        services
            .AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<UserDbContext>()
            .AddDefaultTokenProviders();

        services.AddDbContext<UserDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IIdentityService, IdentityService>();

        return services;
    }
}