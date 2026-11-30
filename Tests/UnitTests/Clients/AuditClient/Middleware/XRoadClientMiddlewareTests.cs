using Directorate.Health.Library.AspMiddleware.Middleware;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Clients.AuditClient.Middleware;

public class XRoadClientMiddlewareTests
{
    [Fact]
    public async Task Invoke_WhenXroadClientHeaderIsPresent_ThenItIsAddedToLogginScope()
    {
        // Setup
        var expectedHeaderValue = "this-is-info-about-xroad";

        var mockLogger = new Mock<ILogger<XRoadClientMiddleware>>();
        RequestDelegate testRequestDelegate = _ => Task.CompletedTask;
        HttpContext testContext = new DefaultHttpContext();
        testContext.Request.Headers.Append("x-road-client", expectedHeaderValue);

        // Test
        var underTest = new XRoadClientMiddleware(testRequestDelegate,
                                                  mockLogger.Object);
        await underTest.InvokeAsync(testContext);

        // Verify
        testContext.Request.Headers.TryGetValue( "x-road-client", out var reqHeaderValue ).Should().BeTrue();
        reqHeaderValue.Should().BeEquivalentTo(expectedHeaderValue);
        testContext.Response.Headers.TryGetValue( "x-road-client", out var resHeaderValue ).Should().BeFalse();
        resHeaderValue.Should().BeNullOrEmpty();

        mockLogger.Verify(x=>x.BeginScope(It.Is<Dictionary<string, object>>(s=> s["x-road-client"] == expectedHeaderValue)),
                          Times.Once);
    }

    [Fact]
    public async Task Invoke_WhenNoXroadClientHeaderIsPresent_ThenNothingIsAddedToLoggingScope()
    {
        // Setup
        var mockLogger = new Mock<ILogger<XRoadClientMiddleware>>();
        RequestDelegate testRequestDelegate = _ => Task.CompletedTask;
        HttpContext testContext = new DefaultHttpContext();

        // Test
        var underTest = new XRoadClientMiddleware(testRequestDelegate,
                                                  mockLogger.Object);
        await underTest.InvokeAsync(testContext);

        // Verify
        testContext.Request.Headers.TryGetValue( "x-road-client", out var reqHeaderValue ).Should().BeFalse();
        reqHeaderValue.Should().BeNullOrEmpty();
        testContext.Response.Headers.TryGetValue( "x-road-client", out var resHeaderValue ).Should().BeFalse();
        resHeaderValue.Should().BeNullOrEmpty();

        mockLogger.Verify(x=>x.BeginScope(It.IsAny<Dictionary<string, object>>()),
                          Times.Never);
    }

    [Theory]
    [InlineData("       ")]
    [InlineData("")]
    [InlineData(null)]
    public async Task Invoke_WhenEmptyXroadClientHeaderIsPresent_ThenNothingIsAddedToLoggingScope(string expectedHeaderValue)
    {
        // Setup
        var mockLogger = new Mock<ILogger<XRoadClientMiddleware>>();
        RequestDelegate testRequestDelegate = _ => Task.CompletedTask;
        HttpContext testContext = new DefaultHttpContext();
        testContext.Request.Headers.Append("x-road-client", expectedHeaderValue);

        // Test
        var underTest = new XRoadClientMiddleware(testRequestDelegate,
                                                  mockLogger.Object);
        await underTest.InvokeAsync(testContext);

        // Verify
        testContext.Response.Headers.TryGetValue( "x-road-client", out var resHeaderValue ).Should().BeFalse();
        resHeaderValue.Should().BeNullOrEmpty();

        mockLogger.Verify(x=>x.BeginScope(It.IsAny<Dictionary<string, object>>()),
                          Times.Never);
    }
}
