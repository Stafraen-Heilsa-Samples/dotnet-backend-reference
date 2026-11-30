using Directorate.Health.Audit.Core.Configuration.Security;
using Directorate.Health.Audit.Core.Contracts.AuditSingle;
using Directorate.Health.Audit.Endpoints.AuditingEndpoints.Endpoints;
using Directorate.Health.Audit.Managers.AuditManager.Interfaces;
using FastEndpoints;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Endpoints.AuditingEndpoints.Endpoints;

public class AuditSingleCreateEndpointTests
{
    [Fact]
    public async Task HandleAsync_Default_CallsAuditing()
    {
        // Setup
        var mockLogger = new Mock<ILogger<AuditSingleCreateEndpoint>>();
        var mockAuditManager = new Mock<IAuditManager>();
        var expectedRequest = new AuditSingleCreateRequest();

        // Test
        var underTest = Factory.Create<AuditSingleCreateEndpoint>(mockLogger.Object, mockAuditManager.Object);
        await underTest.HandleAsync(expectedRequest, CancellationToken.None);
        var observed = underTest.Response;

        // Verify
        underTest.Definition.Routes.Should().Contain("/audit/create");
        underTest.Definition.AuthSchemeNames.Should().Contain(ApikeyConstants.SchemeName);
        underTest.Definition.AllowedClaimTypes.Should().Contain(AuthorizationScope.AuditWrite);

        mockAuditManager.Verify(x=> x.AuditSingleAsync(It.Is<AuditSingleCreateRequest>(s=> s == expectedRequest)),
                                Times.Once);
        mockAuditManager.VerifyNoOtherCalls();
    }
}
