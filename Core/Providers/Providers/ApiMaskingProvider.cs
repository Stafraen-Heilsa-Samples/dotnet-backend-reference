using Directorate.Health.Audit.Core.Providers.Interfaces.Providers;

namespace Directorate.Health.Audit.Core.Providers.Providers;

/// <inheritdoc />
public class ApiMaskingProvider : IApiMaskingProvider
{
    /// <inheritdoc />
    public string MaskSensitive(string apikeyValue)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apikeyValue);

        var split = apikeyValue.Split('.', count: 4);
        ArgumentOutOfRangeException.ThrowIfNotEqual(4, split.Length);

        if (Array.Exists(split, string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("Invalid Apikey, none of the sections can be empty", nameof(apikeyValue));
        }

        return string.Join('.', split.Take(3));
    }
}
