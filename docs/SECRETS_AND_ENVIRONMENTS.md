# Secrets and Environments

## Environment Names

Use exactly:

```text
Development
Staging
Production
```

For .NET:

```bash
ASPNETCORE_ENVIRONMENT=Development
DOTNET_ENVIRONMENT=Development
```

## Local Development

Allowed:

- `.env` copied from `.env.example`
- .NET user secrets
- local Docker Compose secrets
- non-sensitive fake credentials

Not allowed:

- committing real `.env` files
- committing private keys
- committing real tokens
- committing production connection strings

## Staging

Use:

- GitHub/GitLab environment variables
- Kubernetes Secrets
- External Secrets Operator
- SOPS/age
- Vault/OpenBao or cloud secret manager

Staging should be production-like, but may use reduced scale.

## Production

Use:

- CI/CD protected environments
- required reviewers for deployments
- external secret manager if available
- short-lived credentials where possible
- OIDC federation instead of long-lived cloud access keys where possible

## .NET Configuration

Environment variables use double underscores for nested config:

```bash
ConnectionStrings__Default="Host=postgres;Database=project;Username=project;Password=secret"
Authentication__Authority="https://auth.example.com/realms/project"
Observability__Otlp__Endpoint="http://otel-collector:4317"
```

These map to:

```text
ConnectionStrings:Default
Authentication:Authority
Observability:Otlp:Endpoint
```

## Next.js Configuration

Only variables prefixed with `NEXT_PUBLIC_` are safe to expose to the browser.

Allowed:

```bash
NEXT_PUBLIC_API_BASE_URL=https://api.example.com
```

Forbidden:

```bash
NEXT_PUBLIC_CLIENT_SECRET=...
NEXT_PUBLIC_DB_PASSWORD=...
NEXT_PUBLIC_PRIVATE_KEY=...
```

## Files

Commit:

```text
.env.example
.env.local.example
development.env.example
staging.env.example
production.env.example
```

Do not commit:

```text
.env
.env.local
development.env
staging.env
production.env
```
