using System.Xml.Linq;
using Directorate.Health.Tests.UnitTestFramework.Projects;
using FluentAssertions;
using Xunit;

namespace Directorate.Health.Audit.Tests.UnitTests.Architecture;

public class ProjectNamingTests
{
    [Fact]
    public void Projects_MustHave_NamespaceStartingWithDirectorate()
    {
        var projects = SolutionExtensions.GetProjects();
        foreach (var project in projects)
        {
            var rootNamespaceElement = project.ProjectXml.Root.Elements("PropertyGroup").Elements("RootNamespace").FirstOrDefault();
            rootNamespaceElement.Should().NotBeNull();
            rootNamespaceElement.Value.Should().StartWithEquivalentOf("Directorate.Health.");
        }
    }
}
