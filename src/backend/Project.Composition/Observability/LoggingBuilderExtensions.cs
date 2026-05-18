using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;

namespace Project.Composition.Observability;

public static class LoggingBuilderExtensions
{
    public static ILoggingBuilder AddProjectOpenTelemetryLogging(
        this ILoggingBuilder logging,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(logging);
        ArgumentNullException.ThrowIfNull(configuration);

        string serviceName = configuration["Observability:ServiceName"] ?? "Project";
        string? otlpEndpoint = configuration["Observability:Otlp:Endpoint"];

        _ = logging.AddOpenTelemetry(options =>
        {
            options.IncludeFormattedMessage = true;
            options.IncludeScopes = true;
            options.ParseStateValues = true;
            _ = options.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService(serviceName));

            if (!string.IsNullOrWhiteSpace(otlpEndpoint))
            {
                _ = options.AddOtlpExporter(exporterOptions =>
                {
                    exporterOptions.Endpoint = new Uri(otlpEndpoint);
                });
            }
        });

        return logging;
    }
}
