using Directorate.Health.Audit.Core.Configuration.Security;
using Directorate.Health.Audit.Core.Contracts.AuditBulk;
using Directorate.Health.Audit.Endpoints.AuditingEndpoints.Endpoints;
using Directorate.Health.Audit.Managers.AuditManager.Interfaces;
using FastEndpoints;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Endpoints.AuditingEndpoints.Endpoints;

public class AuditBulkCreateEndpointTests
{
    [Fact]
    public async Task HandleAsync_Default_CallsAuditing()
    {
        // Setup
        var mockLogger = new Mock<ILogger<AuditBulkCreateEndpoint>>();
        var mockAuditManager = new Mock<IAuditManager>();
        var expectedRequest = new AuditBulkCreateRequest();

        // Test
        var underTest = Factory.Create<AuditBulkCreateEndpoint>(mockLogger.Object, mockAuditManager.Object);
        await underTest.HandleAsync(expectedRequest, CancellationToken.None);
        var observed = underTest.Response;

        // Verify
        underTest.Definition.Routes.Should().Contain("/audit/bulk");
        underTest.Definition.AuthSchemeNames.Should().Contain(ApikeyConstants.SchemeName);
        underTest.Definition.AllowedClaimTypes.Should().Contain(AuthorizationScope.AuditWrite);

        mockAuditManager.Verify(x=> x.AuditBulkAsync(It.Is<AuditBulkCreateRequest>(s=> s == expectedRequest)),
                                Times.Once);
        mockAuditManager.VerifyNoOtherCalls();
    }
}
