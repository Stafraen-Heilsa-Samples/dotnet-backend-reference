# Docs

The Docs folder contains documentation for the service. This includes architecture documentation, API guides, configuration references, and other technical documentation that helps developers understand and work with the service.

Documentation is an essential part of the development process and should be kept up to date as the service evolves. Good documentation reduces onboarding time for new developers and serves as a reference for the team.

## Relationship to Other Layers

The Docs folder is not part of the Onion Architecture layers; it exists outside the application code to provide supporting documentation. Documentation should describe the behavior and usage of all layers without being coupled to any specific implementation.

## Structure

The Docs folder typically contains:

**Architecture documentation** describes the overall system architecture, including diagrams showing the relationships between layers and external systems. This helps new developers understand how the service fits into the broader ecosystem.

**API documentation** provides detailed information about the API endpoints, including request/response formats, authentication requirements, and example usage. This may supplement the auto-generated Swagger documentation.

**Configuration guides** document all configuration options available in `appsettings.json`, including descriptions of each setting, valid values, and default values.

**Deployment guides** describe how to deploy the service to different environments, including prerequisites, configuration steps, and verification procedures.

**Development guides** provide instructions for setting up a local development environment, running tests, and contributing to the codebase.

### Common Documentation Files

**ARCHITECTURE.md** provides an overview of the system architecture, including diagrams and descriptions of each layer.

**CONFIGURATION.md** documents all configuration options with their descriptions, types, and default values.

**firstrun.md** contains instructions for initial setup and configuration when deploying the service for the first time.

### Images

The **img/** subfolder contains images and diagrams used in the documentation. Use descriptive filenames and include alt text when referencing images in markdown files.

## Do's and Don'ts

### Do's

- Keep documentation up to date as the service evolves
- Use clear, concise language that is accessible to developers of all experience levels
- Include diagrams to illustrate complex concepts
- Provide examples for configuration options and API usage
- Document both happy path and error scenarios
- Use consistent formatting and structure across all documentation files
- Include a table of contents for longer documents

### Don'ts

- Do not include sensitive information (passwords, API keys, connection strings) in documentation
- Do not let documentation become stale; update it when the code changes
- Do not duplicate information that is better maintained elsewhere (e.g., auto-generated Swagger docs)
- Do not assume readers have deep knowledge of the system; explain concepts clearly
- Do not skip documenting error handling and edge cases
- Do not use screenshots for code examples; use code blocks that can be copied
