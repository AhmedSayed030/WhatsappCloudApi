using WhatsappCloudApi.Messages.Objects.Parameters;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.JsonConverters;

/// <summary>
/// JSON converter for button parameters that implements the <see cref="IButtonParameter"/> interface.
/// </summary>
/// <remarks>
/// This converter handles the serialization and deserialization of button parameters used in WhatsApp messages.
/// </remarks>
public class ButtonParameterConverter : JsonConverter<IButtonParameter>
{
    /// <summary>
    /// Reads and converts JSON to an <see cref="IButtonParameter"/> object.
    /// </summary>
    /// <param name="reader">The reader to read JSON from.</param>
    /// <param name="typeToConvert">The type of object to convert.</param>
    /// <param name="options">Options to control the behavior during serialization.</param>
    /// <returns>An <see cref="IButtonParameter"/> object deserialized from JSON.</returns>
    public override IButtonParameter? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected StartObject token");
        
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
            
        // Since we only have one implementation (ButtonParameter), deserialize directly
        return JsonSerializer.Deserialize<ButtonParameter>(root.GetRawText(), options);
    }

    /// <summary>
    /// Writes an <see cref="IButtonParameter"/> object to JSON.
    /// </summary>
    /// <param name="writer">The writer to write JSON to.</param>
    /// <param name="value">The <see cref="IButtonParameter"/> object to convert to JSON.</param>
    /// <param name="options">Options to control the behavior during serialization.</param>
    public override void Write(Utf8JsonWriter writer, IButtonParameter value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}