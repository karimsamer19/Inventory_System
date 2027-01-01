using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using WarehouseModule.Application.Behaviors;

namespace WarehouseModule.Application.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddWarehouseApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.PipelineBehaviors = [typeof(ValidationBehavior<,>)];
        });

        return services;
    }
}
