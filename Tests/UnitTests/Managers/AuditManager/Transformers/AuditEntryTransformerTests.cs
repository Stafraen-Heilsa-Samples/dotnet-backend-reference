using Directorate.Health.Audit.Core.Contracts.AuditSingle;
using Directorate.Health.Audit.Core.Providers.Interfaces;
using Directorate.Health.Audit.Core.Providers.Interfaces.Formatters;
using Directorate.Health.Audit.Core.Providers.Interfaces.Providers;
using Directorate.Health.Audit.Managers.AuditManager.Transformers;
using Directorate.Health.Audit.Repositories.AuditDatabaseAccess.Models;
using FluentAssertions;
using Moq;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Managers.AuditManager.Transformers;

public class AuditEntryTransformerTests
{
    [Fact]
    public void Transform_AuditSingleCreateRequest_ConvertsValuesCorrectly()
    {
        // Setup
        var dummyRequest = new AuditSingleCreateRequest();
        var expectedApikeyValue = 99;
        var expectedGuidValue = "GUID_VALUE_THAT_IS_EXPECTED";
        var expectedAuditData = "This is the audit data, check it out";

        var mockGuidProvider = new Mock<IGuidProvider>();
        mockGuidProvider.Setup(x => x.NewGuid()).Returns(expectedGuidValue);
        var mockDateFormatter = new Mock<IDateFormatter>();
        var mockJsonSerializer = new Mock<IJsonSerializer>();
        mockJsonSerializer.Setup(x => x.Serialize(It.IsAny<AuditSingleCreateRequest>())).Returns(expectedAuditData);

        // Test
        var underTest = new AuditEntryTransformer(mockGuidProvider.Object,
                                                  mockDateFormatter.Object,
                                                  mockJsonSerializer.Object);

        var observed = underTest.Transform(dummyRequest, expectedApikeyValue);
        observed.UniqueId.Should().Be(expectedGuidValue);
        observed.ApikeyId.Should().Be(expectedApikeyValue);
        observed.AuditData.Should().Be(expectedAuditData);
        observed.Version.Should().Be(1);

        // Verify
        mockJsonSerializer.Verify(x => x.Serialize(It.IsAny<AuditSingleCreateRequest>()), Times.AtLeastOnce);
        mockJsonSerializer.VerifyNoOtherCalls();
    }

    [Fact]
    public void Transform_DbAuditEntry_ConvertsValuesCorrectly()
    {
        // Setup
        var expectedDateString = "This is a data formatted correctly";
        var expectedAuditEntry = new DbAuditEntry()
                                 {
                                     UniqueId = "This_is-the-unique-db-id",
                                     Created = DateTimeOffset.Now
                                 };

        var mockGuidProvider = new Mock<IGuidProvider>();
        var mockDateFormatter = new Mock<IDateFormatter>();
        mockDateFormatter.Setup(x => x.ToIso8610(It.IsAny<DateTimeOffset>())).Returns(expectedDateString);
        var mockJsonSerializer = new Mock<IJsonSerializer>();

        // Test
        var underTest = new AuditEntryTransformer(mockGuidProvider.Object,
                                                  mockDateFormatter.Object,
                                                  mockJsonSerializer.Object);

        var observed = underTest.Transform(expectedAuditEntry);
        observed.AuditId.Should().Be(expectedAuditEntry.UniqueId);
        observed.CreateTimestamp.Should().Be(expectedDateString);

        // Verify
        mockDateFormatter.Verify(x => x.ToIso8610(It.IsAny<DateTimeOffset>()), Times.AtLeastOnce);
        mockDateFormatter.VerifyNoOtherCalls();
    }
}
