using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace WarehouseModule.Application.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddWarehouseApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
