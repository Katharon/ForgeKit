using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Project.Application;
using Project.Composition.Observability;
using Project.Infrastructure;

namespace Project.Composition;

public static class ProjectBackendServiceCollectionExtensions
{
    public static IServiceCollection AddProjectBackend(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        _ = services.AddApplication();
        _ = services.AddInfrastructure(configuration);
        _ = services.AddProjectObservability(configuration);

        return services;
    }
}
