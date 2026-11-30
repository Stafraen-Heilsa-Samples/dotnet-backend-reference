using System.Text.Json;
using System.Text.Json.Serialization;
using Directorate.Health.Audit.Core.Providers.Interfaces;

namespace Directorate.Health.Audit.Core.Providers;

/// <inheritdoc />
public class JsonSerializer : IJsonSerializer
{
    private static JsonSerializerOptions serializerOptions = new()
                                                                 {
                                                                     Converters = { new JsonStringEnumConverter() },
                                                                     PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                                                                     PropertyNameCaseInsensitive = true,
                                                                     DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                                                                 };

    /// <inheritdoc />
    public string Serialize<TValue>(TValue value)
    {
        return System.Text.Json.JsonSerializer.Serialize<TValue>(value, serializerOptions);
    }

    /// <inheritdoc />
    public TValue? Deserialize<TValue>(string json)
    {
        return System.Text.Json.JsonSerializer.Deserialize<TValue>(json, serializerOptions);
    }
}
