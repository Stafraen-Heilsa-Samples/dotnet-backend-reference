# .github

The .github folder contains GitHub-specific configuration files including CI/CD workflow definitions, issue templates, and repository settings. These files automate the build, test, and deployment pipeline for the service.

## Workflows

The CI/CD pipeline is implemented using GitHub Actions with two main workflow files that handle different stages of the development lifecycle.

### 01-pr-submitted.yml

This workflow runs when a pull request is submitted or updated. It performs the following steps:

**Build and Test** compiles the solution and runs all unit tests. The workflow uses the .NET SDK specified in `global.json` and restores NuGet packages from the configured feeds.

**Code Coverage** collects code coverage data using Coverlet and uploads the results to SonarCloud for analysis. The coverage threshold is configured in the SonarCloud project settings.

**SonarCloud Analysis** performs static code analysis to identify code quality issues, security vulnerabilities, and code smells. The analysis results are available in the SonarCloud dashboard.

**Docker Build** builds the Docker image to verify that the Dockerfile is valid and the application can be containerized. The image is not pushed to a registry at this stage.

The workflow uses the following secrets:
- `SONAR_TOKEN` for SonarCloud authentication
- `NUGET_FEED_PAT` for accessing private NuGet feeds

### 02-pr-approved.yml

This workflow runs when a pull request is approved and merged to the main branch. It performs the following steps:

**Build and Test** repeats the build and test steps to ensure the merged code is valid.

**Docker Build and Push** builds the Docker image and pushes it to the container registry (`<container-registry>`). The image is tagged with the commit SHA and `latest`.

**Update Kubernetes Manifests** updates the Kubernetes deployment manifests in the ArgoCD infrastructure repositories (`<env>-argo-infra-repo`, one per environment) with the new image tag. This triggers ArgoCD to deploy the new version.

The workflow uses the following secrets:
- `ARGO_INFRA_PAT` for updating the ArgoCD infrastructure repositories
- `NUGET_FEED_PAT` for accessing private NuGet feeds

### Workflow Triggers

The workflows are triggered by the following events:

- `01-pr-submitted.yml`: `pull_request` events (opened, synchronize, reopened)
- `02-pr-approved.yml`: `push` events to the `main` branch

### Environment Variables

Common environment variables used across workflows:

- `DOTNET_VERSION`: The .NET SDK version to use (typically read from `global.json`)
- `SOLUTION_FILE`: The path to the solution file
- `DOCKER_IMAGE_NAME`: The name of the Docker image

## Other Configuration Files

### CODEOWNERS

The `CODEOWNERS` file defines the default reviewers for pull requests. When a PR is opened, the specified teams or individuals are automatically requested as reviewers.

### dependabot.yml

The `dependabot.yml` file configures Dependabot to automatically create pull requests for dependency updates. It specifies which package ecosystems to monitor (NuGet, Docker) and the update schedule.

### pull_request_template.md

The `pull_request_template.md` file provides a template for pull request descriptions. It prompts developers to include relevant information such as the purpose of the change, testing performed, and any breaking changes.

## Relationship to Deployment

The GitHub workflows are the first stage of the deployment pipeline. When code is merged to main:

1. The `02-pr-approved.yml` workflow builds and pushes the Docker image
2. The workflow updates the image tag in the ArgoCD infrastructure repositories
3. ArgoCD detects the change and syncs the Kubernetes deployment
4. The new version is deployed to the Kubernetes cluster

This GitOps approach ensures that the deployed state always matches the configuration in the infrastructure repositories.

## Do's and Don'ts

### Do's

- Keep workflows focused on specific stages of the pipeline
- Use secrets for all sensitive values (tokens, passwords, registry credentials)
- Include meaningful step names that describe what each step does
- Cache NuGet packages and Docker layers to speed up builds
- Run tests in parallel where possible
- Include status checks that must pass before merging

### Don'ts

- Do not hardcode secrets or credentials in workflow files
- Do not skip tests or code analysis steps
- Do not push Docker images without running tests first
- Do not modify workflow files without testing the changes
- Do not use `latest` as the only image tag; always include a specific version tag
- Do not skip the SonarCloud analysis; it is required for code quality tracking
