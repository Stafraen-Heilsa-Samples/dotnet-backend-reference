namespace Directorate.Health.Audit.Core.Providers.Interfaces.Providers;

/// <summary>
/// Generates passwords at different strengths and lengths
/// </summary>
public interface IPasswordProvider
{
    /// <summary>
    /// Generates a new pseudo random password
    /// </summary>
    /// <remarks>
    ///  From https://stackoverflow.com/a/73193043
    /// </remarks>
    /// <param name="length">Number of characters in the password</param>
    /// <param name="maximumNumberOfSymbolsInPassword">The maximum number of symbols to use in the password, increasing this number makes the password more secure but more difficult for a human to remember and use.
    /// Note that the resulting password will never have more symbols than defined by this value but it might have fewer.</param>
    /// <returns>A new password</returns>
    string NewPassword(int length = 64, int maximumNumberOfSymbolsInPassword = 0);
}
