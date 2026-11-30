# Docker

## Base Image
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
```

## Security
- Non-root user: `USER $APP_UID`
- App folder ownership: `RUN chown $APP_UID:$APP_UID /app`
- Install required OpenSSL v3 libraries
- Clean apt cache: `rm -rf /var/lib/apt/lists/*`

## Separate Dockerfiles
- `Dockerfile` - main web API
- `DockerfileCron` - console apps for K8s CronJobs

## Rules
- Dockerfile must NOT build or run tests (CI handles that)
- Follow structure from Stafraen-Heilsa/auth-service/Dockerfile
- Never include secrets or credentials in images
- Use `.dockerignore` for version control files and build artifacts
