using Directorate.Health.Audit.Core.Providers.Interfaces.Providers;

namespace Directorate.Health.Audit.Core.Providers.Providers;

/// <inheritdoc />
public class GuidProvider : IGuidProvider
{
    /// <inheritdoc />
    public string NewGuid()
    {
        return Guid.NewGuid().ToString().Replace("-", string.Empty);
    }
}
