using Microsoft.Extensions.DependencyInjection;
namespace WarehouseModule.Application.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddWarehouseApplication(this IServiceCollection services)
    {
        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
        });
        return services;
    }
}
