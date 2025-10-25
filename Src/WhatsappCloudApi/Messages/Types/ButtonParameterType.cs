namespace WhatsappCloudApi.Messages.Types;

/// <summary>
/// Represents the type of parameter that can be used in a WhatsApp button.
/// Used in conjunction with the JsonStringEnumConverter to ensure proper JSON serialization.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ButtonParameterType
{
    /// <summary>
    /// Represents a payload parameter type. This is serialized as "payload" in JSON.
    /// </summary>
    [JsonStringEnumMemberName("payload")]
    Payload,
    
    /// <summary>
    /// Represents a text parameter type. This is serialized as "text" in JSON.
    /// </summary>
    [JsonStringEnumMemberName("text")]
    Text
}