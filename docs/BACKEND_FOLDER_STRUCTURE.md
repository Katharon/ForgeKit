# Backend Folder Structure

This template uses Clean Architecture plus vertical feature folders.

## Important Principle

Do not organize everything horizontally by technical type.

Avoid this as the main structure in Application:

```text
Application/
  DTOs/
  Commands/
  Queries/
  Validators/
  Services/
```

This becomes hard to navigate when the project grows.

Prefer this:

```text
Application/
  Customers/
    Commands/
    Queries/
    DTOs/
    Validators/
    Services/

  ManagedHosts/
    Commands/
    Queries/
    DTOs/
    Validators/
    Services/
```

## `_FeatureTemplate`

The `_FeatureTemplate` folders are copy/paste placeholders.

Do not put real production code into `_FeatureTemplate`.

When creating a feature, copy and rename `_FeatureTemplate` to the real feature name.

See:

```text
docs/templates/FEATURE_FOLDER_TEMPLATE.md
```

## Domain

```text
Project.Domain/
  Common/
  Seedwork/
  _FeatureTemplate/
    Entities/
    ValueObjects/
    Enums/
    Events/
    Rules/
```

## Application

```text
Project.Application/
  Common/
    Behaviors/
    Exceptions/
    Pagination/
    Security/
  Abstractions/
    Persistence/
    Security/
  _FeatureTemplate/
    Commands/
    Queries/
    DTOs/
    Validators/
    Services/
```

Use `Abstractions/` for cross-feature ports that Infrastructure implements.

## Infrastructure

```text
Project.Infrastructure/
  Persistence/
    Configurations/
      _FeatureTemplate/
    Repositories/
      _FeatureTemplate/
    Migrations/
  Security/
  Files/
  ExternalServices/
    _FeatureTemplate/
  Options/
```

## Composition

```text
Project.Composition/
  Options/
  Observability/
  HealthChecks/
  Authentication/
```

## API

```text
Project.Api/
  Endpoints/
    _FeatureTemplate/
  Contracts/
    _FeatureTemplate/
  Auth/
  Middleware/
  OpenApi/
```

## Worker

```text
Project.Worker/
  HostedServices/
  Jobs/
    _FeatureTemplate/
  Scheduling/
```

## Tests

```text
Project.Domain.Tests/
  _FeatureTemplate/

Project.Application.Tests/
  _FeatureTemplate/

Project.Infrastructure.Tests/
  _FeatureTemplate/

Project.Api.Tests/
  _FeatureTemplate/

Project.Worker.Tests/
  _FeatureTemplate/

Project.Architecture.Tests/
  Rules/
```
