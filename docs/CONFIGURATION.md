# Configuration

## Environments

Use:

```text
Development
Staging
Production
```

## .NET Configuration Sources

Use:

- appsettings.json
- appsettings.Development.json
- appsettings.Staging.json
- appsettings.Production.json
- user secrets for local development
- environment variables
- Kubernetes ConfigMaps and Secrets
- external secret managers where needed

## Environment Variables

Nested configuration uses double underscores:

```bash
ConnectionStrings__Default="Host=postgres;Database=project;Username=project;Password=secret"
Authentication__Authority="http://keycloak:8080/realms/project"
Observability__Otlp__Endpoint="http://otel-collector:4317"
```

This maps to:

```text
ConnectionStrings:Default
Authentication:Authority
Observability:Otlp:Endpoint
```
