# Kubernetes Deployment

ArgoCD GitOps with Helm charts in `.kube/`.

## Flow
GitHub Actions builds image -> pushes to GitHub Container Registry -> updates tag in ArgoCD infra repo -> ArgoCD syncs to cluster.

## Image Tags
- `release/*` -> `latest`
- `qa/*` -> `latest-qa`
- `test/*` -> `latest-dev`

## Health Probes
- Liveness: `/system/alive` (port 8080, period 60s)
- Readiness: `/system/ready` (port 8080, period 30s, initial delay 60s)

## Vault Integration
```yaml
vault.hashicorp.com/agent-inject-secret-appsettings.json: |
    <vault-secret-path>
```
Startup copies Vault output to `appsettings.override.json`.

## Service Identity
- Each service has its own ServiceAccount (`serviceaccount.yaml`) named after the service; never use a shared account such as `<service-account>`
- `serviceAccountName` in the Deployment and CronJobs references that account
- Vault role is `<vault-role>`; its policy only grants the secret path of that ServiceAccount (`<vault-secret-path>`)
- The ServiceAccount name must match the secret path segment, otherwise the pod does not start
- Onboarding requires a platform operator to add the ServiceAccount to the role's bound list (see `.kube/README.md`)

## CronJobs
- Console apps deployed as K8s CronJobs
- Must use `vault.hashicorp.com/agent-pre-populate-only: "true"`
- Set concurrency policies to prevent overlap
- Never print the Vault secret file (e.g. `cat /vault/secret/appsettings.json`); it ends up in the logs

## Prometheus
```yaml
prometheus.io/scrape: "true"
prometheus.io/path: "/system/metrics"
prometheus.io/port: "80"
```

## Rules
- Never hardcode secrets; use Vault
- Always configure liveness and readiness probes
- Use `imagePullPolicy: Always` with static tags
- Do not share a ServiceAccount between services
