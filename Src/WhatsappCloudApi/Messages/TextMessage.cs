namespace WhatsappCloudApi.Messages;

/// <summary>
/// Represents a text message that can be sent through the WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// This class inherits from the base Message class and specifies the message type as Text.
/// </remarks>
public class TextMessage() : Message(MessageType.Text)
{
    /// <summary>
    /// Gets or initializes the text content of the message.
    /// </summary>
    /// <remarks>
    /// This property is serialized with the name "text" when converting to JSON format.
    /// </remarks>
    [JsonPropertyName("text")]
    public TextObject Text { get; init; } = new();
    
}