# Project.Infrastructure

The Infrastructure project contains technical implementations.

Allowed:

- EF Core DbContext
- EF Core mappings
- repository implementations
- migrations
- secret protection
- file storage
- external service clients
- process runners
- provider-specific adapters

Forbidden:

- business decisions that belong to Application or Domain
- HTTP endpoint logic
- frontend code

## Folder Strategy

Infrastructure can be organized by technical concern and by feature where useful.

Recommended:

```text
Persistence/
  Configurations/
    _FeatureTemplate/
  Repositories/
    _FeatureTemplate/
  Migrations/

ExternalServices/
  _FeatureTemplate/

Security/
Files/
Options/
```

Infrastructure implements Application interfaces.
