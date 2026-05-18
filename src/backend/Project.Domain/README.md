# Project.Domain

The Domain project contains the business core.

Allowed:

- entities
- value objects
- domain enums
- domain events
- local invariants
- state transitions
- factory methods
- domain services only when truly domain-level

Forbidden:

- EF Core
- ASP.NET Core
- HTTP
- database-specific code
- dependency injection
- infrastructure provider code
- frontend code

## Folder Strategy

Organize by domain area/aggregate when the project grows.

Template placeholder:

```text
_FeatureTemplate/
  Entities/
  ValueObjects/
  Enums/
  Events/
  Rules/
```

Copy and rename `_FeatureTemplate` to the real domain area, for example `Customers`, `Inventory`, `Jobs`, or `Secrets`.
