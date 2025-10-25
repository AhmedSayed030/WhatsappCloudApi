using WhatsappCloudApi.Messages.Objects.Parameters;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.JsonConverters;

/// <summary>
/// Custom JSON converter for IBodyParameter implementations.
/// </summary>
/// <remarks>
/// Handles serialization and deserialization of different parameter types
/// by analyzing the 'type' property in the JSON.
/// </remarks>
public class BodyParameterConverter : JsonConverter<IBodyParameter>
{
    /// <summary>
    /// Reads and converts JSON to the appropriate IBodyParameter implementation.
    /// </summary>
    /// <param name="reader">The Utf8JsonReader to read from.</param>
    /// <param name="typeToConvert">The type to convert.</param>
    /// <param name="options">Options to control the behavior during deserialization.</param>
    /// <returns>The converted IBodyParameter object.</returns>
    /// <exception cref="JsonException">Thrown when the 'type' property is missing or has an unknown value.</exception>
    public override IBodyParameter? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected StartObject token");
        
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
            
        if (!root.TryGetProperty("type", out var typeElement))
            throw new JsonException("Missing 'type' property");
                
        var typeString = typeElement.GetString()!;
        
        ParameterType? parameterType = typeString == "date_time" ? ParameterType.DateTime : null;

        if (parameterType == null)
        {
            parameterType = Enum.TryParse<ParameterType>(typeString, true, out var type)
                ? type
                : throw new JsonException($"Unknown parameter type: {typeString}");
        }

        // ReSharper disable once SwitchExpressionHandlesSomeKnownEnumValuesWithExceptionInDefault
        return parameterType switch
        {
            ParameterType.Text => JsonSerializer.Deserialize<TextParameter>(root.GetRawText(), options),
            ParameterType.Currency => JsonSerializer.Deserialize<CurrencyParameter>(root.GetRawText(), options),
            ParameterType.DateTime => JsonSerializer.Deserialize<DateTimeParameter>(root.GetRawText(), options),
            _ => throw new JsonException($"Unknown parameter type: {parameterType}")
        };
    }

    /// <summary>
    /// Writes an IBodyParameter object to JSON.
    /// </summary>
    /// <param name="writer">The Utf8JsonWriter to write to.</param>
    /// <param name="value">The IBodyParameter object to convert to JSON.</param>
    /// <param name="options">Options to control serialization behavior.</param>
    public override void Write(Utf8JsonWriter writer, IBodyParameter value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}