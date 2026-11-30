using Directorate.Health.Audit.Core.Providers.Providers;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Core.Providers.Providers;

public class PasswordProviderTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(129, 0)]
    [InlineData(64, -1)]
    [InlineData(64, 65)]
    public void NewPassword_ThrowsError_IfInputIsInvalid(int expectedLength, int expectedNumSymbols)
    {
        // Test
        var underTest = new PasswordProvider();
        var throwsTest = () => underTest.NewPassword(expectedLength, expectedNumSymbols);

        // Verify
        throwsTest.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(12,0)]
    [InlineData(12,2)]
    [InlineData(64,0)]
    [InlineData(64,15)]
    public void NewPassword_Default_ProducesPasswordOfCorrectLengthAndComposition(int expectedLength, int expectedNumSymbols)
    {
        // Test
        var underTest = new PasswordProvider();
        var observed = underTest.NewPassword(expectedLength, expectedNumSymbols);

        // Verify
        observed.Should().HaveLength(expectedLength);
        observed.Where(x => !char.IsLetterOrDigit(x)).Should().HaveCount(expectedNumSymbols);
    }
}
