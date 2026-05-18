# Template Usage

## Rename Project

Linux/macOS:

```bash
./scripts/template/rename-project.sh MyProduct
```

Windows PowerShell:

```powershell
./scripts/template/rename-project.ps1 MyProduct
```

## After Rename

Run:

```bash
dotnet restore src/backend/MyProduct.slnx
dotnet build src/backend/MyProduct.slnx
dotnet test src/backend/MyProduct.slnx
cd src/frontend/web
pnpm install
pnpm lint
pnpm typecheck
pnpm test
```

## Lockfile Note

This template contains a placeholder `pnpm-lock.yaml`.

After initializing a real project, run:

```bash
pnpm install
```

Then commit the generated lockfile.
