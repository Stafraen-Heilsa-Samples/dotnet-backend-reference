using Directorate.Health.Audit.Core.Providers.Providers;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Core.Providers.Providers;

public class StopwatchProviderTests
{
    [Fact]
    public void StartNew_WhenCalled_ReturnsANewRunningInstance()
    {
        var underTest = new StopwatchProvider();

        var observed = underTest.StartNew();

        observed.Should().NotBeSameAs(underTest);
        observed.Elapsed.Should().NotBe(TimeSpan.Zero);
    }

    [Fact]
    public void Start_WhenCalledWhenAlreadyStarted_ThrowsAnError()
    {
        var underTest = new StopwatchProvider();

        underTest.Start();
        var underTest2 = () =>
                         {
                             underTest.Start();
                         };
        underTest2.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Stop_WhenCalledBeforeStart_ThrowsAnError()
    {
        var underTest = new StopwatchProvider();
        var underTest2 = () =>
                         {
                             underTest.Stop();
                         };
        underTest2.Should().Throw<InvalidOperationException>();
    }
}
