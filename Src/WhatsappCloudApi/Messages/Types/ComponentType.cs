namespace WhatsappCloudApi.Messages.Types;

/// <summary>
/// Represents the type of component in a WhatsApp message template.
/// Components are building blocks for template messages that can contain dynamic content.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ComponentType
{
    /// <summary>
    /// Represents a header component of a template message.
    /// Headers typically contain introductory text or media content.
    /// </summary>
    [JsonStringEnumMemberName("header")]
    Header,
    
    /// <summary>
    /// Represents a body component of a template message.
    /// Bodies contain the main content of the message.
    /// </summary>
    [JsonStringEnumMemberName("body")]
    Body,
    
    /// <summary>
    /// Represents a button component of a template message.
    /// Buttons allow for interactive elements in messages.
    /// </summary>
    [JsonStringEnumMemberName("button")]
    Button
}