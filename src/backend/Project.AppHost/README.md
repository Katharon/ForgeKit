# Project.AppHost

Optional .NET Aspire AppHost for local development orchestration.

Use this for Development only unless the team explicitly decides otherwise.

Run:

```bash
dotnet run --project src/backend/Project.AppHost
```

This can orchestrate:

- API
- Worker
- PostgreSQL
- Next.js frontend
- additional local dependencies

Production deployment should use Kubernetes/Helm/Terraform/CI/CD or cloud-native deployment mechanisms.
