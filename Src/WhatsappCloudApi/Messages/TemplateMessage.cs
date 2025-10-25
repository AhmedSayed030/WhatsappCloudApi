

namespace WhatsappCloudApi.Messages;

/// <summary>
/// Represents a template message for the WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// Template messages allow sending pre-approved message templates with customizable parameters.
/// This class inherits from the base Message class with MessageType.Template.
/// </remarks>
public class TemplateMessage() : Message(MessageType.Template)
{
    /// <summary>
    /// Gets or initializes the template configuration for the message.
    /// </summary>
    /// <value>
    /// An object containing template information such as name, language, and components.
    /// </value>
    [JsonPropertyName("template")]
    public TemplateMessageObject Template { get; init; } = new();
}