# Kubernetes and Argo CD Deployments
Contains the deployment scripts needed for the audit-service only. 
The files are configured according to the `<env>-argo-infra-repo` infrastructure repository

# Vault Secrets
Vault stores the appsettings.json file for the service in its entirety. The file followes the following structure
[Clients/AuditClient/appsettings.json](../Clients/AuditClient/appsettings.json)

# Environment Values
- ASPNETCORE_ENVIRONMENT=Production
- CORALOGIX_LOG_URL=https://<coralogix-ingress-url>
