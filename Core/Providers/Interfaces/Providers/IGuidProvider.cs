namespace Directorate.Health.Audit.Core.Providers.Interfaces.Providers;

/// <summary>
/// Generates GUIDs
/// </summary>
public interface IGuidProvider
{
    /// <summary>
    /// Generates a new GUID and returns it as a string
    /// </summary>
    /// <returns>Guid string</returns>
    public string NewGuid();
}
