# Dependencies

## Backend

### Domain

No package dependencies by default.

### Application

Usually:

```text
Microsoft.Extensions.DependencyInjection.Abstractions
Microsoft.Extensions.Options
```

Optional:

```text
FluentValidation
MediatR
```

### Infrastructure

Usually:

```text
Microsoft.EntityFrameworkCore
Npgsql.EntityFrameworkCore.PostgreSQL
Microsoft.EntityFrameworkCore.Design
OpenTelemetry.Extensions.Hosting
Microsoft.AspNetCore.DataProtection
```

### Composition

Usually:

```text
Microsoft.Extensions.Configuration.Abstractions
Microsoft.Extensions.DependencyInjection.Abstractions
OpenTelemetry.Extensions.Hosting
```

### Api

Usually:

```text
Microsoft.AspNetCore.OpenApi
Scalar.AspNetCore
Asp.Versioning.Http
Authentication packages as needed
```

### Worker

Usually:

```text
Microsoft.Extensions.Hosting
```

## Frontend

Core:

```text
next
react
react-dom
typescript
```

UI/forms/state:

```text
@mui/material
@emotion/react
@emotion/styled
react-hook-form
zod
@hookform/resolvers
@tanstack/react-query
```

Testing:

```text
vitest
@testing-library/react
@testing-library/jest-dom
@testing-library/user-event
@playwright/test
```

## Open Source Infrastructure

Recommended building blocks:

```text
PostgreSQL
Keycloak
OpenTelemetry Collector
Prometheus
Grafana
Loki
Tempo
RabbitMQ or NATS
Redis or Valkey
MinIO
```
