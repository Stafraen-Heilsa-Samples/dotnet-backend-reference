namespace Directorate.Health.Audit.Core.Providers.Interfaces.Providers;

/// <summary>
/// Provides methods to mask sensistive parts of an apikey so that it can be displayed in logs and on screens
/// </summary>
public interface IApiMaskingProvider
{
    /// <summary>
    /// Masks the sensitive parts of a given Apikey value so that the information can be displayed on screen
    /// </summary>
    /// <param name="apikeyValue"></param>
    /// <returns>Masked apikey value</returns>
    string MaskSensitive(string apikeyValue);
}
