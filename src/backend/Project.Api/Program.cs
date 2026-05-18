using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Project.Composition;
using Project.Composition.Observability;
using Scalar.AspNetCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

_ = builder.Logging.AddProjectOpenTelemetryLogging(builder.Configuration);

_ = builder.Services.AddProblemDetails();
_ = builder.Services
    .AddHealthChecks()
    .AddCheck("self-live", () => HealthCheckResult.Healthy(), tags: ["live"])
    .AddCheck("self-ready", () => HealthCheckResult.Healthy(), tags: ["ready"]);

_ = builder.Services.AddOpenApi();
_ = builder.Services.AddProjectBackend(builder.Configuration);

WebApplication app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    _ = app.MapOpenApi();
    _ = app.MapScalarApiReference();
}

_ = app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live"),
});

_ = app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
});

await app.RunAsync().ConfigureAwait(false);
