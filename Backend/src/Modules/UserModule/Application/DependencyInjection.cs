using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using UserModule.Application.Features.Authentication.Commands.Register;

namespace UserModule.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddUserApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        // Validators
        services.AddValidatorsFromAssembly(assembly);
        // Handlers
        // Handlers
        services.Scan(scan => scan
            .FromAssemblies(assembly).AddClasses(classes => classes
                .Where(type => type.Name.EndsWith("Handler"))).AsSelf().WithScopedLifetime());

        return services;
    }
}