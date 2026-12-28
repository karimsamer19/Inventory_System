using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace UserModule.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddUserApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddValidatorsFromAssembly(assembly);

        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
        });

        return services;
    }
}
