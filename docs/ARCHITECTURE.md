# Architecture

## Dependency Direction

```text
Project.Domain
  -> no project-specific dependencies

Project.Application
  -> Project.Domain

Project.Infrastructure
  -> Project.Application
  -> Project.Domain

Project.Composition
  -> Project.Application
  -> Project.Infrastructure

Project.Api
  -> Project.Application
  -> Project.Composition

Project.Worker
  -> Project.Application
  -> Project.Composition

Project.Web / Next.js
  -> HTTP API only
```

## Composition Project

Use `Project.Composition` to keep dependency wiring out of Api and Worker.

Composition registers:

- Application services
- Infrastructure services
- options
- health checks
- observability
- external provider adapters

## Transitive Project References

In Api and Worker:

```xml
<DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
```

This helps prevent accidental access to Infrastructure through Composition.

## Domain Map vs Implementation

Create a complete conceptual domain map early.

Do not implement the entire domain upfront.

Domain map may contain:

- classes
- records
- structs
- enums
- relationships
- aggregate boundaries
- important state names

Avoid initially:

- complete property lists
- full method lists
- EF Core navigation properties
- database schema details
- repository interfaces for every entity
