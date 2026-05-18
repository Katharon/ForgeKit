# Aspire

Aspire is included as an optional Development orchestration path.

It is useful for local developer experience, but it is not mandatory for Production.

## Recommended Role

```text
Development:
  Aspire AppHost is recommended for .NET-oriented local orchestration.

Staging/Production:
  Use Kubernetes, Helm, Terraform, GitOps, OpenTelemetry Collector, Prometheus/Grafana/Loki/Tempo, or Azure-native monitoring depending on platform.
```

## JavaScript / Next.js

Current Aspire JavaScript hosting uses:

```csharp
builder.AddJavaScriptApp("web", "../../frontend/web", "dev");
```

Older Aspire versions used:

```csharp
builder.AddNpmApp("web", "../../frontend/web", "dev");
```

This template uses `AddJavaScriptApp` because current Aspire JavaScript hosting supersedes the older NodeJs/AddNpmApp approach.

## Why Keep Docker Compose?

Docker Compose is:

- language-agnostic;
- easy to use in CI;
- familiar to many teams;
- useful even without .NET-specific tooling.

Therefore this template keeps both:

```text
Docker Compose:
  universal local dependency baseline

Aspire AppHost:
  excellent .NET local developer experience
```

## Run Aspire

```bash
dotnet run --project src/backend/Project.AppHost
```

or:

```bash
scripts/dev/aspire.sh
```

## Production Guidance

Do not treat Aspire as the only Production observability solution.

Use proper telemetry storage, dashboards, alerting, retention, and incident workflows.

Recommended production stack options:

```text
OpenTelemetry Collector
Prometheus
Grafana
Loki
Tempo
Azure Monitor / Application Insights if on Azure
```

## Containers

Running PostgreSQL, Keycloak, Redis/Valkey, OpenTelemetry Collector, Prometheus, Grafana, and similar dependencies as containers is appropriate for local development.

For Production, use managed services or hardened Kubernetes deployments depending on your platform.
