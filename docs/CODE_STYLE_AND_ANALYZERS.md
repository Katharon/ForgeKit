# Code Style and Analyzers

This template uses a strict modern analyzer setup.

## Tools

- `.editorconfig`
- built-in .NET analyzers
- code-style analyzers
- `TreatWarningsAsErrors`
- `AnalysisMode=AllEnabledByDefault`
- `StyleCop.Analyzers`
- `Meziantou.Analyzer`

## Why This Instead of Only StyleCop?

StyleCop historically enforced style, ordering, and documentation conventions.

Modern .NET projects usually combine:

```text
.editorconfig
.NET analyzers
Roslyn analyzers
optional StyleCop.Analyzers
CI quality gates
dotnet format
```

This template uses that combined approach.

## Strictness

Warnings are treated as errors.

Security analyzer violations are errors.

Style and maintainability rules are warnings, which become errors because `TreatWarningsAsErrors=true`.

Some rules are intentionally disabled:

```text
CA2007:
  ConfigureAwait is not required for normal ASP.NET Core application code.

CA1303:
  Resource files for every internal string are too heavy for most projects.

SA1101:
  Forcing this. everywhere is not desired.

SA1633:
  File header requirement is disabled by default.
```

## Formatting

Run:

```bash
dotnet format src/backend/Project.slnx
```

Use CI to enforce build and analyzer rules.

## Enterprise vs Pedantic

Default profile:

```text
enterprise-strict
```

This means:

- warnings as errors;
- security/reliability/performance analyzers enabled;
- style consistency enforced;
- StyleCop.Analyzers installed;
- Meziantou.Analyzer installed;
- excessive XML-documentation and file-header requirements are not forced by default.

Pedantic profile:

```text
.editorconfig.pedantic.example
```

Use this if the team explicitly wants StyleCop-like maximum strictness, including XML docs and file headers.

Recommended approach:

```text
Start with enterprise-strict.
Enable pedantic rules only when the team accepts the maintenance cost.
```
