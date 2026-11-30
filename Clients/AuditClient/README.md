# Auditing Service
Backend service intended to be hosted behind a firewall on the internal network.
Records audit entries pertaining to access to health care data from health care systems in Iceland.

Handles requests coming in from services either hosted on or VPN connected to the internal network.

After validation, all messages are saved to the landing database for further processing into the auditing data warehouse.

<!-- TOC -->
* [Auditing Service](#auditing-service)
* [Configuration](#configuration)
  * [Environment configuration](#environment-configuration)
* [Developer Setup](#developer-setup)
  * [User Secrets](#user-secrets)
<!-- TOC -->

# Configuration
## Environment configuration
The following environment variables can be set for the system (if not then they will use reasonable defaults)

| Variable               | Description                                                                                                                        | Default                                        |
|------------------------|------------------------------------------------------------------------------------------------------------------------------------|------------------------------------------------|
| ASPNETCORE_ENVIRONMENT | Default ASP.NET variable, one of Development, Production, Staging                                                                  | Development                                    |


# Developer Setup

- .NET 9 or newer

Main entry point to the system is
```csharp
dotnet Directorate.Health.Audit.Clients.AuditClient.dll
```

## User Secrets
The code leverages .NET secrets, stored under `%APPDATA%\Microsoft\UserSecrets\Directorate.Health.AuditService\secrets.json`
Create this file and the path if it does not exist on your workstation.

Template of the contents
```json
{
  "AuditDatabase:Username": "",
  "AuditDatabase:Password": "",
  "ApiKeyDatabase:Username": "",
  "ApiKeyDatabase:Password": ""
}
```
