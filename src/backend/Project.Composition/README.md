# Project.Composition

The Composition project wires Application and Infrastructure.

Allowed:

- dependency registration
- options binding
- options validation
- health check registration
- observability registration
- authentication/provider composition when shared by hosts

Forbidden:

- business logic
- HTTP endpoints
- EF queries
- worker loops

Api and Worker call Composition, so they do not need to reference Infrastructure directly.
