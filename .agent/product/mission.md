# Mission

Template repository for .NET backend API services at the Directorate of Health in Iceland. Standardized starting point with Onion Architecture, FastEndpoints, Dapper, and full observability.

## Purpose
- Consistent architecture and coding standards across all backend services
- Ready-to-use CI/CD, Kubernetes deployment, and observability
- Rapid bootstrapping of new microservices

## Key Principles
- Onion Architecture with strict inward dependency flow
- FastEndpoints over MVC controllers
- Dapper over Entity Framework
- Structured logging in ECS format
- Kubernetes-native with Vault secret management
- Background jobs as separate console apps, never IHostedService

## Reference Implementations
- Stafraen-Heilsa/template-repo-dotnet-backend - canonical template
- Stafraen-Heilsa/auth-service - production reference
- Stafraen-Heilsa/medical-devices-service - production reference for Dapper, API response patterns
- Stafraen-Heilsa/audit-service - production reference for Kiota-based code generation
