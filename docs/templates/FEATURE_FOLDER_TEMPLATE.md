# Feature Folder Template

Use this template whenever you add a new vertical feature slice.

`_FeatureTemplate` is a copy/paste placeholder. Do not put production code into `_FeatureTemplate`.

Rename `_FeatureTemplate` to the real feature name, for example:

```text
Customers
ManagedHosts
Secrets
JobRuns
Playbooks
```

## Domain

```text
Project.Domain/
  <FeatureName>/
    Entities/
    ValueObjects/
    Enums/
    Events/
    Rules/
```

Use Domain for:

- entities
- value objects
- domain enums
- local invariants
- state transitions
- domain events
- aggregate-specific rules

Do not put EF Core, API DTOs, or infrastructure details here.

## Application

```text
Project.Application/
  <FeatureName>/
    Commands/
    Queries/
    DTOs/
    Validators/
    Services/
```

Use Application for:

- use cases
- command/query handlers or services
- application DTOs/results
- validation
- authorization at use-case level
- interfaces/ports required from Infrastructure

Do not put EF Core or ASP.NET Core endpoint code here.

## Infrastructure

```text
Project.Infrastructure/
  Persistence/
    Configurations/
      <FeatureName>/
    Repositories/
      <FeatureName>/
  ExternalServices/
    <FeatureName>/
```

Use Infrastructure for:

- EF Core mappings
- repository implementations
- migrations
- external service clients
- file/process/provider adapters

Infrastructure implements Application interfaces.

## API

```text
Project.Api/
  Endpoints/
    <FeatureName>/
  Contracts/
    <FeatureName>/
```

Use API for:

- HTTP routes
- request/response contracts
- endpoint mapping
- status codes
- HTTP-specific validation/mapping

Do not put business logic or direct EF Core access here.

## Worker

```text
Project.Worker/
  Jobs/
    <FeatureName>/
```

Use Worker for:

- background job host glue
- polling/scheduled processing
- long-running operational tasks

The Worker should delegate business decisions to Application.

## Tests

```text
Project.Domain.Tests/
  <FeatureName>/

Project.Application.Tests/
  <FeatureName>/

Project.Infrastructure.Tests/
  <FeatureName>/

Project.Api.Tests/
  <FeatureName>/

Project.Worker.Tests/
  <FeatureName>/
```

Add tests only where the feature touches behavior.
