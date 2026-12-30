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
using UserModule.Infrastructure.Configuration;
using UserModule.Application.Interfaces.Configuration;
using UserModule.Application.Interfaces.Security;
using UserModule.Infrastructure.Security;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using BuildingBlocks.Application.Authorization;
using UserModule.Infrastructure.Authorization;
using UserModule.Infrastructure.UnitOfWork;

namespace UserModule.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddUserInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = EnvironmentConfiguration.GetConnectionDbString(configuration);

        // User Identity
        services
            .AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<UserDbContext>()
            .AddDefaultTokenProviders();

        // Add Database
        services.AddDbContext<UserDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Repository
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IRoleCommandRepository, RoleCommandRepository>();

        // Idenity
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        // Security
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPermissionChecker, PermissionChecker>();

        // Unit Of Work
        services.AddScoped<ICommitChanges, CommitChanges>();

        // JWT Options
        services.AddJwtOptions(configuration);
        services.AddScoped<ITokenSettings, TokenSettings>();

        // Security
        services.AddScoped<IUserStatusChecker, UserStatusChecker>();

        return services;
    }
}