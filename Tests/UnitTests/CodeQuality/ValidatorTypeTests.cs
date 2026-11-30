using System.Reflection;
using FluentAssertions;
using Xunit;
using AssemblyExtensions = Digital.Health.Library.DependencyInjection.AssemblyExtensions;

namespace Directorate.Health.Audit.Tests.UnitTests.CodeQuality;

/// <summary>
/// Verifies that no validators in the system are implementing the FluentValidation class, the FastEndpoint class must be implemented
/// for the validation to be picked up automatically
/// </summary>
public class ValidatorTypeTests
{
    [Fact]
    public void Validators_MustNotImplement_FluentValidationAbstractValidator()
    {
        var ourAssemblyNamespace = string.Join(".", Assembly.GetExecutingAssembly().FullName?.Split('.').Take(2).ToArray()!);
        var allAssemblies = AssemblyExtensions.LoadedAssemblies.Value;
        // Check every type to see if they inherit directly from the FluentValidation library
        foreach (var assembly in allAssemblies.Where(r => r.FullName.StartsWith(ourAssemblyNamespace)))
        {
            var allTypes = assembly.GetExportedTypes();
            foreach (var type in allTypes.Where(x=>x.BaseType != null && !string.IsNullOrEmpty(x.BaseType.FullName)))
            {
                type.BaseType.FullName.Should().NotStartWith("FluentValidation.AbstractValidator", "all validators must inherit the Validator<T> type from FastEndpoints (otherwise they wont be applied correctly by the library)");
            }
        }
    }
}
