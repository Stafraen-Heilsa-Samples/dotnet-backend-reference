using System.Diagnostics;
using System.Reflection;
using DotNetProjectParser;

namespace Directorate.Health.Tests.UnitTestFramework.Projects;

public static class SolutionExtensions
{
    private static Lazy<List<Project>> projects = new(() =>
                                                      {
                                                          return GetSolutionDirectory().GetFiles("*.csproj", SearchOption.AllDirectories)
                                                                                       .Where(x=> !x.FullName.Contains("DependencyInjection") && !x.FullName.Contains("Tests")) // Exclude DI and Tests assemblies
                                                                                       .Select(Project.Construct)
                                                                                       .ToList();
                                                      });
    /// <summary>
    /// Finds the directory containing the current solution file
    /// </summary>
    /// <returns></returns>
    public static DirectoryInfo GetSolutionDirectory()
    {
        // Start searching up from the current directory until we find the first directory containing a .sln file
        var currentDirectoryPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? Directory.GetCurrentDirectory();
        Debug.Print($"currentDirectoryPath={currentDirectoryPath}");

        var directory = new DirectoryInfo(currentDirectoryPath);
        while (directory != null && directory.GetFiles("*.sln").Length == 0)
        {
            directory = directory.Parent;
        }

        ArgumentNullException.ThrowIfNull(directory);
        return directory;
    }


    public static IEnumerable<Project> GetProjects(string underPathSegment = null)
    {
        // Normalize the directory separator characters
        underPathSegment = underPathSegment?.Replace('/', Path.DirectorySeparatorChar);
        return underPathSegment == null
            ? projects.Value
            : projects.Value.Where(x => x.FullPath.Contains(underPathSegment, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public static IEnumerable<ProjectItem> GetProjectReferences(this Project project)
    {
        return project.Items.Where(x => x.ItemType == "ProjectReference");
    }

    public static IEnumerable<ProjectItem> GetPackageReferences(this Project project)
    {
        return project.Items.Where(x => x.ItemType == "PackageReference");
    }
}
