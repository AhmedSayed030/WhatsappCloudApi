using WhatsappCloudApi.Messages.Objects.Parameters;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.JsonConverters;

/// <summary>
/// JSON converter for IHeaderParameter objects that handles serialization and deserialization
/// based on the parameter type.
/// </summary>
public class HeaderParameterConverter : JsonConverter<IHeaderParameter>
{
    /// <summary>
    /// Reads and converts the JSON to an IHeaderParameter implementation based on the "type" property.
    /// </summary>
    /// <param name="reader">The Utf8JsonReader to read from.</param>
    /// <param name="typeToConvert">The type of object to convert to.</param>
    /// <param name="options">Options to control the serialization behavior.</param>
    /// <returns>An implementation of IHeaderParameter based on the parameter type.</returns>
    /// <exception cref="JsonException">Thrown when JSON format is invalid or parameter type is unknown.</exception>
    public override IHeaderParameter? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected StartObject token");

        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
            
        if (!root.TryGetProperty("type", out var typeElement))
            throw new JsonException("Missing 'type' property");
                
        var typeString = typeElement.GetString()!;
        var parameterType = Enum.TryParse<ParameterType>(typeString, true, out var type)
            ? type
            : throw new JsonException($"Unknown parameter type: {typeString}");
            
        // ReSharper disable once SwitchExpressionHandlesSomeKnownEnumValuesWithExceptionInDefault
        return parameterType switch
        {
            ParameterType.Text => JsonSerializer.Deserialize<TextParameter>(root.GetRawText(), options),
            ParameterType.Image => JsonSerializer.Deserialize<ImageParameter>(root.GetRawText(), options),
            ParameterType.Document => JsonSerializer.Deserialize<DocumentParameter>(root.GetRawText(), options),
            ParameterType.Video => JsonSerializer.Deserialize<VideoParameter>(root.GetRawText(), options),
            ParameterType.Currency => JsonSerializer.Deserialize<CurrencyParameter>(root.GetRawText(), options),
            _ => throw new JsonException($"Unknown parameter type: {parameterType}")
        };
    }

    /// <summary>
    /// Writes an IHeaderParameter object to JSON.
    /// </summary>
    /// <param name="writer">The Utf8JsonWriter to write to.</param>
    /// <param name="value">The IHeaderParameter object to convert to JSON.</param>
    /// <param name="options">Options to control the serialization behavior.</param>
    public override void Write(Utf8JsonWriter writer, IHeaderParameter value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}