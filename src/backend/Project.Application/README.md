# Project.Application

The Application project contains use cases and application-level rules.

Allowed:

- commands
- queries
- use-case services/handlers
- DTOs/results
- validators
- application exceptions
- interfaces/ports for Infrastructure
- authorization and tenant/customer access checks at use-case level

Forbidden:

- EF Core
- DbContext
- ASP.NET Core endpoint code
- PostgreSQL-specific code
- external provider SDK implementation details
- frontend code

## Folder Strategy

Prefer vertical feature folders over horizontal global folders.

Recommended:

```text
_FeatureTemplate/
  Commands/
  Queries/
  DTOs/
  Validators/
  Services/
```

Avoid designing the whole project as:

```text
DTOs/
Commands/
Queries/
Validators/
Services/
```

unless the project is tiny.

`Abstractions/` is allowed for cross-feature ports, for example persistence, security, clocks, files, or messaging.
