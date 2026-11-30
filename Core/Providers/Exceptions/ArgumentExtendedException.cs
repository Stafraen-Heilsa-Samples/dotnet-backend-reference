using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Directorate.Health.Audit.Core.Providers.Exceptions;

/// <inheritdoc />
/// <summary>
/// Expanded extensions methods for ArgumentException
/// </summary>
public class ArgumentExtendedException : ArgumentException
{
    /// <summary>Throws an <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.</summary>
    /// <param name="value">The argument to validate as not being contained within other <paramref name="other"/>.</param>
    /// <param name="other">The value to compare with <paramref name="value"/>.</param>
    /// <param name="paramName">The name of the parameter with which <paramref name="value"/> corresponds.</param>
    public static void ThrowIfContains(string value, string other, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (other != null && other.Contains(value))
        {
            throw new ArgumentException($"{other} must not contain {value}", paramName);
        }
    }
}
