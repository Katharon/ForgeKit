# Testing

## Test Projects

```text
Project.Domain.Tests
Project.Application.Tests
Project.Infrastructure.Tests
Project.Api.Tests
Project.Worker.Tests
Project.Architecture.Tests
Project.E2E.Tests
```

## Domain Tests

Type: unit tests  
Tool: xUnit  
No DB, HTTP, DI container, filesystem, or network.

## Application Tests

Type: unit tests  
Tool: xUnit  
Use fakes/mocks for Application interfaces.

## Infrastructure Tests

Type: unit tests for pure logic; integration tests for real boundaries.  
Tool: xUnit + Testcontainers where needed.

Use integration tests for:

- EF Core/PostgreSQL
- migrations
- filesystem
- secret protection
- process runners
- external provider adapters

## API Tests

Mostly integration tests.  
Tool: xUnit + WebApplicationFactory.

Test:

- routes
- status codes
- auth behavior
- validation
- response shape
- DI wiring

## Frontend Tests

Component tests:

```text
Vitest + React Testing Library
```

E2E tests:

```text
Playwright
```

## Smoke Tests

Smoke tests verify basic system viability:

```text
API starts
Frontend starts
DB reachable
Health endpoints healthy
Login or fake login works
One critical flow works
Worker starts
```
