using Directorate.Health.Audit.Core.Providers.Interfaces.Providers;
using Directorate.Health.Library.AspMiddleware.Middleware;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Clients.AuditClient.Middleware;

public class CorrelationIdMiddlewareTests
{
    [Fact]
    public async Task Invoke_AssignsLoggingScope_AndAppliesCorrelationIdToRequestAndResponse()
    {
        // Expectations
        var expectedGuid = "this-is-our-expected-guid";

        // Setup
        var mockLogger = new Mock<ILogger<CorrelationIdMiddleware>>();
        RequestDelegate testRequestDelegate = _ => Task.CompletedTask;
        HttpContext testContext = new DefaultHttpContext();

        // Test
        var underTest = new CorrelationIdMiddleware(testRequestDelegate,
                                                    mockLogger.Object);
        await underTest.InvokeAsync(testContext);

        // Verify
        testContext.Request.Headers.TryGetValue( "x-correlation-id", out var reqHeaderValue ).Should().BeTrue();
        reqHeaderValue.Should().NotBeEmpty();
        testContext.Response.Headers.TryGetValue( "x-correlation-id", out var resHeaderValue ).Should().BeTrue();
        resHeaderValue.Should().NotBeEmpty();

        mockLogger.Verify(x=>x.BeginScope(It.Is<Dictionary<string, object>>(s=> s["x-correlation-id"] != string.Empty)),
                          Times.Once);
    }

    [Fact]
    public async Task Invoke_AssignsLoggingScope_AndAppliesCorrelationIdOnlyToResponseIfAlreadyOnRequest()
    {
        // Expectations
        var expectedGuid = "this-is-our-expected-guid";

        // Setup
        var mockLogger = new Mock<ILogger<CorrelationIdMiddleware>>();
        RequestDelegate testRequestDelegate = _ => Task.CompletedTask;
        HttpContext testContext = new DefaultHttpContext();
        testContext.Request.Headers.Append("x-correlation-id", expectedGuid);

        // Test
        var underTest = new CorrelationIdMiddleware(testRequestDelegate,
                                                    mockLogger.Object);
        await underTest.InvokeAsync(testContext);

        // Verify
        testContext.Response.Headers.TryGetValue( "x-correlation-id", out var resHeaderValue ).Should().BeTrue();
        resHeaderValue.Should().BeEquivalentTo(expectedGuid);
    }

    [Theory]
    [InlineData("       ")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Invoke_AssignsLoggingScope_AndAppliesCorrelationIdToRequestAndResponseIfHeaderPassedInIsEmpty(string expectedHeaderValue)
    {
        // Setup
        var mockLogger = new Mock<ILogger<CorrelationIdMiddleware>>();
        RequestDelegate testRequestDelegate = _ => Task.CompletedTask;
        HttpContext testContext = new DefaultHttpContext();
        testContext.Request.Headers.Append("x-correlation-id", expectedHeaderValue);

        // Test
        var underTest = new CorrelationIdMiddleware(testRequestDelegate,
                                                    mockLogger.Object);
        await underTest.InvokeAsync(testContext);

        // Verify
        testContext.Request.Headers.TryGetValue( "x-correlation-id", out var reqHeaderValue ).Should().BeTrue();
        reqHeaderValue.Should().NotBeEmpty(); // Value should have been changed
        testContext.Response.Headers.TryGetValue( "x-correlation-id", out var resHeaderValue ).Should().BeTrue();
        resHeaderValue.Should().NotBeEmpty();
    }
}
