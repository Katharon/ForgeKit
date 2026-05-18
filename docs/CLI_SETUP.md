# CLI Setup Commands

## Backend

```bash
mkdir -p src/backend
cd src/backend

dotnet new sln -n Project
# With modern SDKs this may create Project.slnx.
# If a .sln is created, convert when supported:
dotnet sln migrate Project.sln

dotnet new classlib -n Project.Domain
dotnet new classlib -n Project.Application
dotnet new classlib -n Project.Infrastructure
dotnet new classlib -n Project.Composition
dotnet new web -n Project.Api
dotnet new worker -n Project.Worker

dotnet sln Project.slnx add Project.Domain/Project.Domain.csproj
dotnet sln Project.slnx add Project.Application/Project.Application.csproj
dotnet sln Project.slnx add Project.Infrastructure/Project.Infrastructure.csproj
dotnet sln Project.slnx add Project.Composition/Project.Composition.csproj
dotnet sln Project.slnx add Project.Api/Project.Api.csproj
dotnet sln Project.slnx add Project.Worker/Project.Worker.csproj

dotnet add Project.Application/Project.Application.csproj reference Project.Domain/Project.Domain.csproj
dotnet add Project.Infrastructure/Project.Infrastructure.csproj reference Project.Application/Project.Application.csproj
dotnet add Project.Infrastructure/Project.Infrastructure.csproj reference Project.Domain/Project.Domain.csproj
dotnet add Project.Composition/Project.Composition.csproj reference Project.Application/Project.Application.csproj
dotnet add Project.Composition/Project.Composition.csproj reference Project.Infrastructure/Project.Infrastructure.csproj
dotnet add Project.Api/Project.Api.csproj reference Project.Application/Project.Application.csproj
dotnet add Project.Api/Project.Api.csproj reference Project.Composition/Project.Composition.csproj
dotnet add Project.Worker/Project.Worker.csproj reference Project.Application/Project.Application.csproj
dotnet add Project.Worker/Project.Worker.csproj reference Project.Composition/Project.Composition.csproj
```

Add to Api and Worker:

```xml
<DisableTransitiveProjectReferences>true</DisableTransitiveProjectReferences>
```

## Frontend

```bash
mkdir -p src/frontend
cd src/frontend

pnpm create next-app web --ts --eslint --app --src-dir --use-pnpm
cd web

pnpm add @mui/material @emotion/react @emotion/styled
pnpm add react-hook-form zod @hookform/resolvers
pnpm add @tanstack/react-query
pnpm add -D vitest jsdom @testing-library/react @testing-library/jest-dom @testing-library/user-event
pnpm add -D @playwright/test
pnpm exec playwright install
```

## Optional Aspire AppHost

```bash
cd src/backend

dotnet new aspire-apphost -n Project.AppHost
dotnet sln Project.slnx add Project.AppHost/Project.AppHost.csproj
dotnet add Project.AppHost/Project.AppHost.csproj reference Project.Api/Project.Api.csproj
dotnet add Project.AppHost/Project.AppHost.csproj reference Project.Worker/Project.Worker.csproj
dotnet add Project.AppHost/Project.AppHost.csproj package Aspire.Hosting.AppHost
dotnet add Project.AppHost/Project.AppHost.csproj package Aspire.Hosting.PostgreSQL
```

Run:

```bash
dotnet run --project Project.AppHost
```

## Local .NET Tools

```bash
dotnet tool restore
```

Included tools:

```text
dotnet-ef
reportgenerator
```

## Aspire JavaScript / Next.js AppHost

Current Aspire JavaScript hosting:

```bash
dotnet add Project.AppHost/Project.AppHost.csproj package Aspire.Hosting.JavaScript
```

AppHost code:

```csharp
builder.AddJavaScriptApp("web", "../../frontend/web", "dev")
    .WithExternalHttpEndpoints();
```

Older Aspire versions used `AddNpmApp`. Prefer `AddJavaScriptApp` for current Aspire versions.
