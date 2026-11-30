FROM mcr.microsoft.com/dotnet/aspnet:10.0.15 AS base
WORKDIR /app
EXPOSE 8080

COPY . .

# Pull in Ubuntu security fixes released after the base image was published
RUN apt-get update && apt-get upgrade -y && rm -rf /var/lib/apt/lists/*

# Grant the USER ownership of the app folder so that
# we are able to override the appsettings.json later on in deployment
RUN chown $APP_UID:$APP_UID /app

# LIMITED USER FOR .NET
# https://github.com/dotnet/dotnet-docker/discussions/4995
USER $APP_UID

ENTRYPOINT ["dotnet", "Directorate.Health.Audit.Clients.AuditClient.dll"]
