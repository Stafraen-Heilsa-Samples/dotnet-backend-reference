# Unit Testing

## Framework
- xUnit, FluentAssertions, Moq, Coverlet
- `Directorate.Health.Library.UnitTestFramework` for Dapper mock helpers

## Architecture Tests
Automated validation in the test project:
- `LayeringTests` - layer dependency rules
- `ProjectReferencesTests` - reference constraints
- `ForbiddenLibraryTests` - banned packages
- `FileStructureTests` - folder conventions
- `ConfigurationTests` - configuration patterns
- `ProjectNamingTests` - naming conventions
- `MethodNamingTests` - async suffix conventions
- `CodeNotAllowedTests` - banned code patterns
- `ValidatorTypeTests` - FluentValidation conventions

## Coverage
- Target: 65% of critical codepaths
- Critical code: security, encryption, exception handling, business logic

## Project Configuration
```xml
<IsTestProject>true</IsTestProject>
```

## Rules
- Use FluentAssertions over native Assert
- Mock all external dependencies
- Architecture tests must pass to maintain layer integrity
- Never modify tests to make them pass unless explicitly asked
