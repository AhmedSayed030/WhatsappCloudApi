namespace WhatsappCloudApi.JsonConverters.Factors;

/// <summary>
/// Factory for creating JSON converters for classes that derive from MediaObjectBase.
/// This factory is responsible for creating appropriate converters for different media object types.
/// </summary>
public class MediaObjectBaseConverterFactory : JsonConverterFactory
{
    /// <summary>
    /// Determines whether the converter can convert the specified type.
    /// </summary>
    /// <param name="typeToConvert">The type to check for conversion compatibility.</param>
    /// <returns>True if the type is derived from MediaObjectBase; otherwise, false.</returns>
    public override bool CanConvert(Type typeToConvert)
        => typeof(MediaObjectBase).IsAssignableFrom(typeToConvert);

    /// <summary>
    /// Creates a converter for the specified type.
    /// </summary>
    /// <param name="typeToConvert">The type for which to create a converter.</param>
    /// <param name="options">The serialization options to use.</param>
    /// <returns>A JsonConverter instance for the specified type.</returns>
    public override JsonConverter? CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var converterType = typeof(MediaObjectTypedConverter<>).MakeGenericType(typeToConvert);
        return (JsonConverter?)Activator.CreateInstance(converterType);
    }
}