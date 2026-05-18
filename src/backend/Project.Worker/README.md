# Project.Worker

The Worker project hosts background and long-running operations.

Allowed:

- hosted services
- polling loops
- scheduled jobs
- queue consumers
- background orchestration

Forbidden:

- HTTP endpoint logic
- UI logic
- direct business rule duplication

Worker should call Application use cases and use Infrastructure through Composition.
