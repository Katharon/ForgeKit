using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Project.Application;
using Project.Composition.Observability;
using Project.Infrastructure;

namespace Project.Composition;

public static class DependencyInjection
{
    public static IServiceCollection AddProjectBackend(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddApplication();
        services.AddInfrastructure(configuration);
        services.AddProjectObservability(configuration);

        return services;
    }
}
