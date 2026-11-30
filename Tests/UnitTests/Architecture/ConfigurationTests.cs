using Directorate.Health.Tests.UnitTestFramework.Projects;
using FluentAssertions;
using FluentAssertions.Extensions;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Architecture;

public class ConfigurationTests
{
    [Fact]
    public void AllWarnings_MustBe_TreatedAsErrorsForAllConfigurationTypes()
    {
        var rootBuildPropsFile = SolutionExtensions.GetSolutionDirectory().GetFiles("Directory.Build.props").FirstOrDefault();
        rootBuildPropsFile.Should().NotBeNull("there must exist a Directoary.Build.props file at the root of the solution");

        var contents = string.Join(' ', File.ReadAllLines(rootBuildPropsFile.FullName));
        contents.Should().ContainEquivalentOf("<TreatWarningsAsErrors>true</TreatWarningsAsErrors>", $"All projects must treat warnings as ERRORS");
        contents.Should().NotContainEquivalentOf("<TreatWarningsAsErrors>false</TreatWarningsAsErrors>", $"All projects must treat warnings as ERRORS, it is not allowed to turn this off!");
    }
}
