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
        var serviceName = configuration["Observability:ServiceName"] ?? "Project";
        var otlpEndpoint = configuration["Observability:Otlp:Endpoint"];

        logging.AddOpenTelemetry(options =>
        {
            options.IncludeFormattedMessage = true;
            options.IncludeScopes = true;
            options.ParseStateValues = true;
            options.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService(serviceName));

            if (!string.IsNullOrWhiteSpace(otlpEndpoint))
            {
                options.AddOtlpExporter(exporterOptions =>
                {
                    exporterOptions.Endpoint = new Uri(otlpEndpoint);
                });
            }
        });

        return logging;
    }
}
