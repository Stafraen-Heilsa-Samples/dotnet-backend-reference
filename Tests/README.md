# Tests

The Tests folder contains the unit test projects for the service. In the Onion Architecture, tests sit outside the main application layers and verify the behavior of each layer independently. The testing strategy emphasizes unit tests that mock dependencies to isolate the code under test, along with architectural tests that enforce layering rules and code quality standards.

This folder contains test projects that verify the correctness of the application code, enforce architectural constraints, and ensure code quality standards are maintained. Tests are an essential part of the development workflow and are executed automatically in the CI/CD pipeline.

## Relationship to Other Layers

Tests reference all layers of the application but are not referenced by any production code. They verify the behavior of each layer independently by mocking dependencies. The test projects have access to internal types through `InternalsVisibleTo` attributes when needed.

Tests enforce the architectural rules of the Onion Architecture by programmatically validating project references and ensuring that dependencies flow in the correct direction (inward toward Core).

## Internal Libraries Used in This Layer

| Package | Description |
|---------|-------------|
| Directorate.Health.Library.UnitTestFramework | Base implementations and utilities for unit tests written using xUnit and Moq, including Dapper mocking extensions |
| Directorate.Health.Library.FastEndpoints | Utility methods for FastEndpoints, used for endpoint testing |
| Directorate.Health.Library.Prometheus | Utility methods for Prometheus, used for mocking metrics providers |
| Directorate.Health.Library.ApikeyAuthentication | Standard implementation of API key authentication, used for mocking authentication |
| Directorate.Health.Library.Dapper | Utility methods for Dapper, used in UnitTestFramework for mocking database operations |

## Structure

The Tests folder typically contains one or more test projects:

**UnitTests** is the main test project containing unit tests for all layers. It is organized into subfolders that mirror the main solution structure:

- **Architecture/** contains tests that enforce architectural rules such as layering constraints, project naming conventions, and configuration requirements
- **CodeQuality/** contains tests that enforce code quality standards such as method naming conventions and forbidden code patterns
- **Clients/** contains tests for the Clients layer including exception handlers
- **Endpoints/** contains tests for endpoint classes
- **Managers/** contains tests for manager classes and transformers
- **Repositories/** contains tests for data access classes
- **Core/** contains tests for Core layer components

**UnitTestFramework** (optional) is a shared library containing test utilities, mock extensions, and base test classes that are reused across test projects.

### Test Categories

**Architecture Tests** enforce structural rules programmatically:

- `LayeringTests.cs` verifies that project references follow the Onion Architecture rules (e.g., Clients must not reference Repositories directly, Endpoints must not reference Repositories)
- `ProjectNamingTests.cs` verifies that project names follow naming conventions
- `ConfigurationTests.cs` verifies that `TreatWarningsAsErrors` is enabled in Directory.Build.props
- `FileStructureTests.cs` verifies that files are organized correctly
- `ForbiddenLibraryTests.cs` verifies that forbidden libraries are not referenced
- `ProjectReferencesTests.cs` verifies project reference patterns

**Code Quality Tests** enforce coding standards:

- `MethodNamingTests.cs` verifies that async methods end with "Async" and boolean methods don't start with "Is"
- `CodeNotAllowedTests.cs` verifies that forbidden code patterns are not used
- `ValidatorTypeTests.cs` verifies that validators follow naming conventions

**Unit Tests** verify the behavior of individual components:

- Repository tests mock `IDbConnection` using `DbConnectionMockExtensions` to verify SQL queries and data access logic
- Manager tests mock repositories and other dependencies to verify business logic
- Endpoint tests mock managers to verify request handling and response formatting
- Transformer tests verify data conversion logic

### Testing Patterns

**Repository Testing** uses the `DbConnectionMockExtensions` from the UnitTestFramework to mock Dapper operations:

```csharp
[Fact]
public async Task CreateAsync_Should_ReturnEntity()
{
    // Arrange
    var mockConnection = new Mock<IDbConnection>();
    mockConnection.SetupDapperAsync(db => 
        db.QuerySingleResilientAsync<DbEntity>(It.IsAny<string>(), ...))
        .ReturnsAsync(new DbEntity { Id = 1 });
    
    var dataAccess = new EntityDataAccess(mockConnection.Object, ...);
    
    // Act
    var result = await dataAccess.CreateAsync(entity);
    
    // Assert
    result.Should().NotBeNull();
    result.Id.Should().Be(1);
    
    // Verify SQL executed
    mockConnection.VerifyDapperSql(sql => sql.Contains("INSERT INTO"));
}
```

**Manager Testing** mocks repositories and verifies business logic:

```csharp
[Fact]
public async Task ProcessAsync_Should_CallRepository()
{
    // Arrange
    var mockDataAccess = new Mock<IEntityDataAccess>();
    var mockTransformer = new Mock<IEntityTransformer>();
    var manager = new EntityManager(mockDataAccess.Object, mockTransformer.Object);
    
    // Act
    await manager.ProcessAsync(request);
    
    // Assert
    mockDataAccess.Verify(x => x.CreateAsync(It.IsAny<DbEntity>()), Times.Once);
}
```

**Base Test Class** provides common setup for mocked loggers:

```csharp
public class BaseTest
{
    protected Mock<ILogger<T>> SetupDisabledLogger<T>() => new Mock<ILogger<T>>();
    protected Mock<ILoggerFactory> SetupLoggerFactoryWithDisabledLoggers() => ...;
}
```

### Test Execution

Tests are executed using xUnit with the following tools:

- **xUnit** as the test framework
- **Moq** for mocking dependencies
- **FluentAssertions** for readable assertions
- **Coverlet** for code coverage collection

Tests are run automatically in the CI/CD pipeline during the `01-pr-submitted.yml` workflow. Code coverage results are sent to SonarCloud for analysis.

## Do's and Don'ts

### Do's

- Write unit tests for all public methods in managers, repositories, and endpoints
- Use the `DbConnectionMockExtensions` for mocking Dapper operations
- Use FluentAssertions for readable and maintainable assertions
- Organize tests to mirror the main solution structure
- Include architectural tests to enforce layering rules
- Include code quality tests to enforce coding standards
- Mock all external dependencies to isolate the code under test
- Use descriptive test names that explain what is being tested

### Don'ts

- Do not write integration tests in the UnitTests project; keep them separate
- Do not skip architectural tests; they prevent architectural drift
- Do not use real database connections in unit tests; always mock
- Do not test implementation details; test behavior through public interfaces
- Do not create tests that depend on execution order
- Do not skip code coverage; it is tracked in SonarCloud
- Do not use Thread.Sleep in tests; use async/await patterns
