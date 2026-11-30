using Directorate.Health.Audit.Core.Providers.Formatters;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Core.Providers.Formatters;

public class DateFormatterTests
{
    [Fact]
    public void ToIso8610_Default_UsesCorrectFormat()
    {
        var expectedDate = new DateTimeOffset(2024,12,03,03,15,25,23,500, TimeSpan.Zero);
        var expectedDateString = "2024-12-03T03:15:25.023Z";

        var underTest = new DateFormatter();
        var observed = underTest.ToIso8610(expectedDate);
        observed.Should().Be(expectedDateString);
    }

    [Fact]
    public void ToDateFormat_Default_UsesCorrectFormat()
    {
        var expectedDate = new DateTimeOffset(2024,12,03,03,15,25,23,500, TimeSpan.Zero);
        var expectedDateString = "2024-12-03";

        var underTest = new DateFormatter();
        var observed = underTest.ToDateFormat(expectedDate);
        observed.Should().Be(expectedDateString);
    }

    [Fact]
    public void ToDateTimeFormat_Default_UsesCorrectFormat()
    {
        var expectedDate = new DateTimeOffset(2024,12,03,03,15,25,23,500, TimeSpan.Zero);
        var expectedDateString = "2024-12-03 03:15:25";

        var underTest = new DateFormatter();
        var observed = underTest.ToDateTimeFormat(expectedDate);
        observed.Should().Be(expectedDateString);
    }
}
