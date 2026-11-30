using Directorate.Health.Audit.Core.Contracts.Apikey;
using Directorate.Health.Audit.Core.Contracts.AuditSingle;
using Directorate.Health.Audit.Core.Providers;
using Directorate.Health.Audit.Core.Providers.Interfaces.Formatters;
using Directorate.Health.Audit.Core.Providers.Interfaces.Providers;
using Directorate.Health.Audit.Managers.AuditManager.Transformers;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Interfaces;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Models;
using Directorate.Health.Library.ApikeyAuthentication.Interfaces.Accessors;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Managers.AuditManager;

public class AuditManagerTests
{
    [Fact]
    public async Task AuditSingleAsync_Default_ShouldCallTheCorrectMethodsAndReturnAValidUniqueId()
    {
        // Setup
        var expectedGuidValue = Guid.NewGuid().ToString();
        var expectedCreatedDate = DateTimeOffset.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

        var mockLogger = new Mock<ILogger<Audit.Managers.AuditManager.AuditManager>>();

        // Have the audit entry data access simply pass through the incoming entry
        var mockAuditEntryDataAccess = new Mock<IAuditEntryDataAccess>();
        mockAuditEntryDataAccess.Setup(x => x.CreateSingleAuditAsync(It.IsAny<DbAuditEntry>())).ReturnsAsync((DbAuditEntry inEntry) => inEntry);

        var mockGuidProvider = new Mock<IGuidProvider>();
        mockGuidProvider.Setup(x => x.NewGuid()).Returns(expectedGuidValue);

        var mockDateFormatter = new Mock<IDateFormatter>();
        mockDateFormatter.Setup(x => x.ToIso8610(It.IsAny<DateTimeOffset>())).Returns(expectedCreatedDate);

        var realAuditEntryTransformer = new AuditEntryTransformer(mockGuidProvider.Object,
                                                                  mockDateFormatter.Object,
                                                                  new JsonSerializer());

        var mockApikeyAccessor = new Mock<IApikeyAccessor>();
        mockApikeyAccessor.Setup(x => x.GetApikeyAsync()).ReturnsAsync(new Directorate.Health.Library.ApikeyAuthentication.Contracts.Apikey { Id = 99});

        // Test
        var underTest = new Audit.Managers.AuditManager.AuditManager(mockLogger.Object,
                                                                     mockAuditEntryDataAccess.Object,
                                                                     realAuditEntryTransformer,
                                                                     mockApikeyAccessor.Object);

        var request = new AuditSingleCreateRequest();
        var result = await underTest.AuditSingleAsync(request);

        // Verify
        result.AuditId.Should().BeEquivalentTo(expectedGuidValue);
        result.CreateTimestamp.Should().BeEquivalentTo(expectedCreatedDate);

        mockApikeyAccessor.Verify(x=>x.GetApikeyAsync(), Times.AtLeastOnce);
        mockApikeyAccessor.Verify(x=>x.GetApikeyAsync(It.IsAny<string>()), Times.Never);
    }
}
