namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents a reaction to a WhatsApp message.
/// </summary>
public class ReactionObject
{
    /// <summary>
    /// Gets or sets the ID of the message being reacted to.
    /// </summary>
    /// <value>The unique identifier of the message.</value>
    [JsonPropertyName("message_id")]
    public string MessageId { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the emoji used as the reaction.
    /// </summary>
    /// <value>The emoji character used in the reaction.</value>
    [JsonPropertyName("emoji")]
    public string Emoji { get; set; } = null!;
}