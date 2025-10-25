namespace WhatsappCloudApi.Messages;

/// <summary>
/// Represents a reaction message in WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// A reaction message allows sending emoji reactions to previously sent messages.
/// </remarks>
public class ReactionMessage() : Message(MessageType.Reaction)
{
    /// <summary>
    /// Gets or initializes the reaction object containing the reaction details.
    /// </summary>
    /// <value>
    /// An object containing information about the reaction, such as the emoji and message ID.
    /// </value>
    [JsonPropertyName("reaction")]
    public ReactionObject Reaction { get; init; } = new();
}