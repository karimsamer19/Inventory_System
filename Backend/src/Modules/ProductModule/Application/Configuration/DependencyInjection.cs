
using Microsoft.Extensions.DependencyInjection;

namespace ProductModule.Application.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddProductApplication(this IServiceCollection services)
    {
        return services;
    }
}
