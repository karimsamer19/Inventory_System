using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using UserModule.Application.Features.Authentication.Commands.Login;
using UserModule.Application.Features.Authentication.Commands.Logout;
using UserModule.Application.Features.Authentication.Commands.Register;
using UserModule.Application.Features.Roles.Commands.AddPermissionToRole;

namespace UserModule.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddUserApplication(
        this IServiceCollection services)
    {
        // Validators
        services.AddValidatorsFromAssemblyContaining<RegisterValidator>();

        // Handlers
        services.AddScoped<LoginHandler>();
        services.AddScoped<LogoutHandler>();
        services.AddScoped<RegisterHandler>();
        services.AddScoped<AddPermissionToRoleHandler>();
        // services.AddScoped<RefreshTokenHandler>();

        return services;
    }
}