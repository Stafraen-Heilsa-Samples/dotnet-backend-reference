namespace Directorate.Health.Audit.Core.Providers.Interfaces.Formatters;

/// <summary>
/// Provides formatting implementations for various datetime objects
/// </summary>
public interface IDateFormatter
{
    /// <summary>
    /// Formats the date object to the ISO 8610 format
    /// </summary>
    /// <param name="dateTimeOffset"></param>
    /// <returns>Formatted date object</returns>
    string ToIso8610(DateTimeOffset dateTimeOffset);

    /// <summary>
    /// Formats the date object to only a date format
    /// </summary>
    /// <param name="dateTimeOffset"></param>
    /// <returns>A formatted string containing only the date part</returns>
    string ToDateFormat(DateTimeOffset dateTimeOffset);

    /// <summary>
    /// Formats the date object to include both date and time components
    /// </summary>
    /// <param name="dateTimeOffset"></param>
    /// <returns>A formatted string containing both a date and time component</returns>
    string ToDateTimeFormat(DateTimeOffset dateTimeOffset);
}
