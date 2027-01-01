using api.Authorization;
using BuildingBlocks.Application.Authorization;
using Microsoft.AspNetCore.Authorization;
using ProductModule.Application.Authorization;
using UserModule.Application.Authorization;
using WarehouseModule.Application.Authorization;

namespace api.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddCustomAuthorization(
        this IServiceCollection services)
    {
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

        services.AddSingleton<IPermissionProvider, UserPermissionProvider>();
        services.AddSingleton<IPermissionProvider, ProductPermissionProvider>();
        services.AddSingleton<IPermissionProvider, WarehousePermissionProvider>();

        services.AddAuthorization();

        return services;
    }
}
