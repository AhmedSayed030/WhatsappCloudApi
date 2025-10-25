namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents an object used to mark a WhatsApp message as read.
/// This class encapsulates the data needed for the 'mark as read' API request.
/// </summary>
/// <param name="messageId">The ID of the message to be marked as read.</param>
public class MarkMessageAsReadObject(string messageId)
{
    /// <summary>
    /// Gets or sets the messaging product. Default is "whatsapp".
    /// </summary>
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = "whatsapp";
    
    /// <summary>
    /// Gets or sets the status of the message. Default is "read".
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = "read";
    
    /// <summary>
    /// Gets or sets the ID of the message to be marked as read.
    /// </summary>
    [JsonPropertyName("message_id")]
    public string MessageId { get; set; } = messageId;

    /// <summary>
    /// Creates a new instance of the <see cref="MarkMessageAsReadObject"/> class.
    /// </summary>
    /// <param name="messageId">The ID of the message to be marked as read.</param>
    /// <returns>A new <see cref="MarkMessageAsReadObject"/> instance.</returns>
    public static MarkMessageAsReadObject Create(string messageId) => new(messageId);
}