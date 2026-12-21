using System.Reflection;
using api.Authorization;

namespace api.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddCustomAuthorization(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            var permissions = typeof(PermissionNames)
                .GetNestedTypes(BindingFlags.Public)
                .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static))
                .Where(field => field.IsLiteral && !field.IsInitOnly)
                .Select(field => field.GetRawConstantValue()?.ToString())
                .Where(permission => !string.IsNullOrWhiteSpace(permission));

            foreach (var permission in permissions)
            {
                options.AddPolicy(permission!, policy =>
                    policy.RequireClaim("permission", permission!));
            }
        });

        return services;
    }
}