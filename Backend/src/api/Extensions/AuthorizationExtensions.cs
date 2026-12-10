namespace api.Extensions;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddCustomAuthorization(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("Users.View", policy =>
                policy.RequireClaim("permission", "Users.View"));

            options.AddPolicy("Users.Create", policy =>
                policy.RequireClaim("permission", "Users.Create"));

            options.AddPolicy("Users.Update", policy =>
                policy.RequireClaim("permission", "Users.Update"));

            options.AddPolicy("Users.Delete", policy =>
                policy.RequireClaim("permission", "Users.Delete"));
        });

        return services;
    }
}