using Directorate.Health.Audit.Core.Providers.Providers;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Core.Providers.Providers;

public class GuidProviderTests
{
    [Fact]
    public void NewGuid_WhenCreated_ContainsNoDashes()
    {
        var underTest = new GuidProvider();
        underTest.NewGuid().Should().NotContainAny("-");
    }
}
