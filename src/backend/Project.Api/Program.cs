using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Project.Composition;
using Project.Composition.Observability;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddProjectOpenTelemetryLogging(builder.Configuration);

builder.Services.AddProblemDetails();
builder.Services
    .AddHealthChecks()
    .AddCheck("self-live", () => HealthCheckResult.Healthy(), tags: ["live"])
    .AddCheck("self-ready", () => HealthCheckResult.Healthy(), tags: ["ready"]);

builder.Services.AddOpenApi();
builder.Services.AddProjectBackend(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live"),
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready"),
});

app.Run();

public partial class Program
{
}
