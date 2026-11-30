# .NET Backend Reference (Audit Service)

This repository is a reference implementation of the Stafræn Heilsa .NET backend template ([Stafraen-Heilsa/template-repo-dotnet-backend](https://github.com/Stafraen-Heilsa/template-repo-dotnet-backend)). It is based on the real audit-service, which records audit entries for lookups made into healthcare data.

> [!IMPORTANT]
> This code is illustrative. It shows how the template is used in a real service and is not intended for reuse without review. Secrets, hostnames, people and infrastructure names have been replaced with placeholders such as `<vault-role>` or `https://<coralogix-ingress-url>`, so the deployment files do not work as-is.

> [!NOTE]
> Package versions in this repository are indicative. They show which packages are used, not which versions to pin. Projects delivered to Stafræn Heilsa must use versions that include the latest security patches and must keep them current, as described in the development handbook (Þróunarhandbók) and technology policy (Tæknistefna).

## Architecture Overview

The solution follows the Onion Architecture pattern with the following layers (from outermost to innermost):

**Clients/** contains the application entry point, the `AuditClient` web API service. This is the composition root where all dependencies are wired together.

**Endpoints/** contains FastEndpoints API endpoint definitions and request validators that handle HTTP requests and delegate to managers.

**Managers/** contains the business logic layer that orchestrates operations between endpoints and repositories.

**Repositories/** contains the data access layer that abstracts database interactions.

**Core/** contains shared contracts, configuration and providers that are referenced by all other layers.

**DependencyInjection/** contains the service registration infrastructure that wires together all components.

**Tests/** contains unit tests and architectural tests that verify the correctness of the application.

**SQL/** contains database initialization scripts.

**Infrastructure/** is reserved for internal library projects for cross-cutting concerns. This service has none.

**Docs/** contains documentation, including [how to send audit entries](Docs/howto.md) and the [project description](Docs/Index.md) (in Icelandic).

**.agent/** contains product context and coding standards for AI coding agents.

**.github/** contains GitHub Actions workflow definitions for CI/CD.

**.kube/** contains Kubernetes deployment manifests for ArgoCD-based deployments.

Each layer has its own README.md file explaining its purpose, structure, and how it relates to other layers. Those files come from the template, so they describe the general pattern and use template names such as `YourService`.

![Architecture Overview and Deliverables](Docs/architecture.png "Architecture Overview and Deliverables")

## Getting Started

1. Clone this repository
2. Configure access to the Stafraen-Heilsa GitHub NuGet feed (`https://nuget.pkg.github.com/Stafraen-Heilsa/index.json`), which hosts the `Directorate.Health.Library.*` packages
3. Run the SQL scripts in the `SQL/` folder to create the database schema; set your own password in `SQL/3-users-and-logins.sql` first
4. Set the database credentials with .NET user secrets, see [Clients/AuditClient/README.md](Clients/AuditClient/README.md)
5. Run `dotnet build AuditService.sln` and `dotnet test AuditService.sln`

To start your own service, use the template repository rather than copying this one.

## Technology Stack

- .NET 10.0
- ASP.NET Core with FastEndpoints
- Dapper for data access with resilient query patterns
- SQL Server
- Serilog for structured logging in ECS format
- Prometheus for metrics collection
- Kubernetes deployment with HashiCorp Vault integration
- ArgoCD for GitOps continuous delivery
- GitHub Actions for CI/CD pipelines

## Root-Level Files

### Solution and Build Configuration

**AuditService.sln** is the solution file that references all projects in the repository.

**Directory.Build.props** contains global MSBuild properties that apply to all projects in the solution: target framework, nullable reference types, `TreatWarningsAsErrors`, documentation file generation and the code analyzers (Microsoft.CodeAnalysis.NetAnalyzers, SonarAnalyzer.CSharp, StyleCop.Analyzers).

### Code Quality Configuration

**global.ruleset** defines the code analysis rules that apply to all projects.

**stylecop.json** configures StyleCop analyzer settings.

**SonarLint.xml** configures SonarLint analyzer settings for local development.

**.editorconfig** defines coding style settings for editors and IDEs.

### Docker Configuration

**Dockerfile** defines the runtime image for the web API service. The CI pipeline publishes the application first and copies the output into the image.

**.dockerignore** specifies files and directories to exclude from the Docker build context.

### GitHub Configuration

**.github/CODEOWNERS** defines the default reviewers for pull requests.

## Internal Libraries

The solution uses `Directorate.Health.Library.*` NuGet packages for cross-cutting concerns such as API key authentication, middleware, Dapper extensions, FastEndpoints utilities, health checks, Prometheus metrics and Serilog configuration. The package references are in the individual project files.

## CI/CD Pipeline

The workflows are in `.github/workflows/`. They use the shared actions in `Stafraen-Heilsa/github-actions`.

**00-pr-review.yml** runs an AI code review on feature pull requests. The review criteria are published in the [gervigreind](https://github.com/Stafraen-Heilsa-Samples/gervigreind) repository.

**01-pr-submitted.yml** runs when a pull request is submitted. It builds the solution, runs tests, and publishes artifacts.

**02-pr-approved.yml** runs when a pull request review is approved. It tags the branch, builds the Docker image, pushes it to GitHub Container Registry, publishes the contracts NuGet package, and updates the ArgoCD infrastructure repositories.

**maintenance-clean-packages.yml** removes old container versions from the registry.

See [.github/README.md](.github/README.md) for the template's general description of the CI/CD workflows.

## Deployment

The service is deployed to Kubernetes using ArgoCD for GitOps continuous delivery. The Helm chart in `.kube/` defines:

- A Kubernetes Deployment with health probes and Vault integration
- A Kubernetes Service with LoadBalancer type
- A ServiceAccount dedicated to the service

See [.kube/README.md](.kube/README.md) for details.

## Development Guidelines

For detailed development guidelines, refer to the Development Handbook (Þróunarhandbók) published by Stafræn Heilsa at [stafraenheilsa.is](http://stafraenheilsa.is/).
