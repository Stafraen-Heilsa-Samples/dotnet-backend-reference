using Directorate.Health.Audit.Core.Providers.Interfaces.Formatters;

namespace Directorate.Health.Audit.Core.Providers.Formatters;

/// <inheritdoc />
public class DateFormatter : IDateFormatter
{
    /// <inheritdoc />
    public string ToIso8610(DateTimeOffset dateTimeOffset)
    {
        return dateTimeOffset.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
    }

    /// <inheritdoc />
    public string ToDateFormat(DateTimeOffset dateTimeOffset)
    {
        return dateTimeOffset.ToString("yyyy-MM-dd");
    }

    /// <inheritdoc />
    public string ToDateTimeFormat(DateTimeOffset dateTimeOffset)
    {
        return dateTimeOffset.ToString("yyyy-MM-dd HH:mm:ss");
    }
}
