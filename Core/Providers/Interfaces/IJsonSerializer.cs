using System.Diagnostics.CodeAnalysis;

namespace Directorate.Health.Audit.Core.Providers.Interfaces;

/// <summary>
/// Provides DI friendly functionality to serialize objects or value types to JSON and
/// deserialize JSON into objects or value types.
/// </summary>
public interface IJsonSerializer
{
    /// <summary>
    /// Converts the provided value into a <see cref="string"/>.
    /// </summary>
    /// <typeparam name="TValue">The type of the value to serialize.</typeparam>
    /// <returns>A <see cref="string"/> representation of the value.</returns>
    /// <param name="value">The value to convert.</param>
    public string Serialize<TValue>(TValue value);

    /// <summary>
    /// Parses the text representing a single JSON value into a <typeparamref name="TValue"/>.
    /// </summary>
    /// <typeparam name="TValue">The type to deserialize the JSON value into.</typeparam>
    /// <returns>A <typeparamref name="TValue"/> representation of the JSON value.</returns>
    /// <param name="json">JSON text to parse.</param>
    public TValue? Deserialize<TValue>([StringSyntax(StringSyntaxAttribute.Json)] string json);
}
