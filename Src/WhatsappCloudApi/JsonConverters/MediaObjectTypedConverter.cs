using WhatsappCloudApi.Messages.Objects.MediaReference;

namespace WhatsappCloudApi.JsonConverters;

/// <summary>
/// Custom JSON converter for media objects that handles both ID and URL references.
/// </summary>
/// <typeparam name="T">The type of media object being converted, must derive from MediaObjectBase.</typeparam>
public class MediaObjectTypedConverter<T> : JsonConverter<T> 
    where T : MediaObjectBase, new()
{
    /// <summary>
    /// Reads and converts the JSON to type <typeparamref name="T"/>.
    /// </summary>
    /// <param name="reader">The reader to read JSON from.</param>
    /// <param name="typeToConvert">The type to convert the JSON to.</param>
    /// <param name="options">The serializer options to use.</param>
    /// <returns>The converted media object of type <typeparamref name="T"/>.</returns>
    /// <exception cref="JsonException">Thrown when neither 'id' nor 'link' property is found.</exception>
    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) 
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected StartObject token");
        
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var obj = new T
        {
            Reference = new MediaReference()
        };

        // Handle "id" and "link" properties
        if (root.TryGetProperty("id", out var id))
        {
            obj.Reference.Key = id.GetString()!;
            obj.Reference.Type = MediaReferenceType.Id;
        }
        else if (root.TryGetProperty("link", out var url))
        {
            obj.Reference.Key = url.GetString()!;
            obj.Reference.Type = MediaReferenceType.Link;
        }
        else
        {
            throw new JsonException("Expected either 'id' or 'link' property.");
        }

        // Iterate over properties and map them
        foreach (var prop in typeof(T).GetProperties().Where(p => p.Name != nameof(MediaObjectBase.Reference)))
        {
            var jsonPropertyName = prop
                .GetCustomAttributes(typeof(JsonPropertyNameAttribute), true)
                .FirstOrDefault() is JsonPropertyNameAttribute attr
                ? attr.Name
                : options.PropertyNamingPolicy?.ConvertName(prop.Name) ?? prop.Name;

            if (root.TryGetProperty(jsonPropertyName, out var jsonProp))
            {
                var value = JsonSerializer.Deserialize(jsonProp.GetRawText(), prop.PropertyType, options);
                prop.SetValue(obj, value);
            }
        }

        return obj;
    }

    /// <summary>
    /// Writes a media object as JSON.
    /// </summary>
    /// <param name="writer">The writer to write JSON to.</param>
    /// <param name="value">The value to convert to JSON.</param>
    /// <param name="options">The serializer options to use.</param>
    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        // Write "id" or "link" based on the reference type
        writer.WriteString(value.Reference.Type == MediaReferenceType.Id ? "id" : "link", value.Reference.Key);

        // Write other properties
        foreach (var prop in typeof(T).GetProperties().Where(p => p.Name != nameof(MediaObjectBase.Reference)))
        {
            var propValue = prop.GetValue(value);
            if (propValue == null) continue;

            var jsonName = prop.GetCustomAttributes(typeof(JsonPropertyNameAttribute), false)
                .Cast<JsonPropertyNameAttribute>()
                .FirstOrDefault()?.Name ?? JsonNamingPolicy.CamelCase.ConvertName(prop.Name);

            writer.WritePropertyName(jsonName);
            JsonSerializer.Serialize(writer, propValue, propValue.GetType(), options);
        }

        writer.WriteEndObject();
    }
}