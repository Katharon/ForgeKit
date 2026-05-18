# GitHub Repository Setup

## Repository Name

Recommended:

```text
dotnet-nextjs-clean-architecture-template
```

Alternative:

```text
cleanarch-dotnet-nextjs-devsecops-template
```

The first one is clearer and easier to remember.

## Description

Use:

```text
Enterprise template repository for .NET 10 backends and Next.js 16 frontends with Clean Architecture, Aspire, Kubernetes, GitOps, DevSecOps, and OpenTelemetry.
```

## Visibility

Use `Public` if this is intended as a reusable public template.

Use `Private` if you want to polish and validate it before publishing.

## Initial GitHub Page Options

When creating the repository from the GitHub UI:

```text
Add README: Off
Add .gitignore: No .gitignore
Add license: No license
```

Reason: this template already contains README, .gitignore, and LICENSE.

## Turn It Into a Template Repository

After creating and pushing the files:

1. Open the repository on GitHub.
2. Go to `Settings`.
3. Go to `General`.
4. Find `Template repository`.
5. Enable it.

Then GitHub shows a `Use this template` button.

## Topics

Recommended topics:

```text
template-repository
dotnet
aspnet-core
csharp
nextjs
react
typescript
tailwindcss
clean-architecture
ddd
vertical-slice-architecture
kubernetes
helm
terraform
gitops
argocd
fluxcd
devsecops
opentelemetry
aspire
github-actions
gitlab-ci
```

## First Push

```bash
git init
git add .
git commit -m "Initial template baseline"
git branch -M main
git remote add origin git@github.com:Katharon/dotnet-nextjs-clean-architecture-template.git
git push -u origin main
```

## First Release

```bash
git tag v0.9.0
git push origin v0.9.0
```

Then create a GitHub Release from that tag.

## Recommended Repository Settings

Enable:

- Template repository
- Issues
- Discussions, optional
- Secret scanning
- Push protection
- Dependabot alerts
- Dependabot security updates
- Code scanning

Protect `main`:

- Require pull request before merging
- Require status checks to pass
- Require review from Code Owners, once CODEOWNERS is configured
- Disallow force pushes
- Disallow deletions


## Recommended Ruleset

Create a branch ruleset named `Protect main`:

```text
Enforcement status: Active
Target branches: Include default branch
Restrict deletions: On
Block force pushes: On
Require a pull request before merging: On
Require status checks to pass: On, after workflows are green
Require code scanning results: Off until CodeQL is green
Require deployments to succeed: Off until deployment workflows are real
```

For a solo maintainer, keep production environment `Prevent self-review` off.

## Recommended Merge Settings

```text
Allow squash merging: On
Allow merge commits: Off
Allow rebase merging: Off or optional
Automatically delete head branches: On
```
