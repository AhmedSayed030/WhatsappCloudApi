namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents a context object used in WhatsApp Cloud API messages.
/// Used to quote/reply to a previous message.
/// </summary>
public class ContextObject
{
    /// <summary>
    /// Gets or sets the ID of the message this context refers to.
    /// This ID identifies the message being quoted or replied to.
    /// </summary>
    [JsonPropertyName("message_id")] 
    public string MessageId { get; set; } = null!;
}