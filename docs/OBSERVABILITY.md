# Observability

## Signals

Use:

```text
logs
metrics
traces
health checks
audit logs
```

## Open Source Stack

Recommended:

```text
OpenTelemetry Collector
Prometheus
Grafana
Loki
Tempo
```

## Health Endpoints

Expose:

```text
/health/live
/health/ready
```

## Logging

Log:

- operation name
- correlation ID
- user ID where appropriate
- tenant/customer ID where appropriate
- entity IDs
- duration
- safe error details

Never log secrets.
