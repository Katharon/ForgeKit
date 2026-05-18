# Quality Gates

## Required Gates

- build passes
- unit tests pass
- integration tests pass where applicable
- architecture tests pass
- frontend lint passes
- frontend typecheck passes
- frontend tests pass
- E2E tests pass for changed critical flows
- no secrets committed
- no architecture boundary violations
- docs updated for behavior/config/architecture changes

## Recommended CI Gates

```text
dotnet restore
dotnet build
dotnet test
pnpm install
pnpm lint
pnpm typecheck
pnpm test
Playwright for E2E
CodeQL
Dependency Review
Dependabot
```
