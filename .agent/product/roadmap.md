# Product Roadmap

## Phase 1: Template Foundation
- Onion Architecture with FastEndpoints, Dapper, and full observability
- CI/CD pipelines with GitHub Actions, Docker, and Kubernetes deployment
- Directorate NuGet package integration for logging, metrics, health checks, and middleware
- API key authentication and authorization
- Exception handling with ProblemDetails
- Background job support via separate console app CLIs
- SQL Server database with numbered migration scripts
- Architecture tests enforcing layer boundaries and prohibited libraries

## Phase 2: Ongoing
- Keep Directorate NuGet packages up to date as new versions are released
- Align with latest .NET runtime (currently net10.0)
- Add new standards as patterns are discovered across production services
- Incorporate lessons learned from production reference implementations (auth-service, medical-devices-service, audit-service)
