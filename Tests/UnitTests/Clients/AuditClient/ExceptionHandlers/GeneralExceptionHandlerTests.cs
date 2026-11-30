using Directorate.Health.Audit.Clients.AuditClient.ExceptionHandlers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Clients.AuditClient.ExceptionHandlers;

public class GeneralExceptionHandlerTests
{
    [Fact]
    public async Task TryHandleAsync_Default_WritesOutProblemDetails()
    {
        // Expectations
        var expectedException = new InvalidOperationException();

        // Setup
        var mockLogger = new Mock<ILogger<GeneralExceptionHandler>>();
        var testHttpContext = new DefaultHttpContext();

        // Test
        var underTest = new GeneralExceptionHandler(mockLogger.Object);
        var observed = await underTest.TryHandleAsync(testHttpContext, expectedException, CancellationToken.None);

        // Verify
        observed.Should().BeTrue();
    }
}
