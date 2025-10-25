using WhatsappCloudApi.Messages.Objects.Components;

namespace WhatsappCloudApi.JsonConverters;


/// <summary>
/// JSON converter for the <see cref="ComponentBase"/> class hierarchy.
/// Handles deserialization of component types based on a "type" discriminator field in the JSON.
/// </summary>
public class ComponentBaseJsonConverter : JsonConverter<ComponentBase>
{
    /// <summary>
    /// Reads and converts the JSON to a <see cref="ComponentBase"/> object.
    /// </summary>
    /// <param name="reader">The reader to read JSON from.</param>
    /// <param name="typeToConvert">The type of the object to convert.</param>
    /// <param name="options">Options to control the behavior during deserialization.</param>
    /// <returns>A <see cref="ComponentBase"/> instance of the appropriate derived type.</returns>
    /// <exception cref="JsonException">Thrown when the JSON is missing the type discriminator or the component type is unknown.</exception>
    public override ComponentBase Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {        
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected StartObject token");
        
        using var doc = JsonDocument.ParseValue(ref reader);
        if (!doc.RootElement.TryGetProperty("type", out var typeProperty))
        {
            throw new JsonException("Missing type discriminator");
        }
                
        // Parse the type from the JSON and map it to the proper enum value.
        var typeString = typeProperty.GetString()!;
        var componentType = Enum.TryParse<ComponentType>(typeString, true, out var type)
            ? type
            : throw new JsonException($"Unknown component type: {typeString}");

        // Determine which derived type should be instantiated.
        var targetType = componentType switch
        {
            ComponentType.Header => typeof(HeaderComponent),
            ComponentType.Body => typeof(BodyComponent),
            ComponentType.Button => typeof(ButtonComponent),
            _ => throw new JsonException($"Unknown component type: {componentType}")
        };

        var rawText = doc.RootElement.GetRawText();
        var result = JsonSerializer.Deserialize(rawText, targetType, options);
        return (ComponentBase)result!;
    }

    /// <summary>
    /// Writes a <see cref="ComponentBase"/> object to JSON.
    /// </summary>
    /// <param name="writer">The writer to write JSON to.</param>
    /// <param name="value">The <see cref="ComponentBase"/> object to convert to JSON.</param>
    /// <param name="options">Options to control serialization behavior.</param>
    public override void Write(Utf8JsonWriter writer, ComponentBase value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}