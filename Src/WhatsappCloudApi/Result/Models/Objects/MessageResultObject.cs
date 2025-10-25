namespace WhatsappCloudApi.Result.Models.Objects;

/// <summary>
/// Represents the result object for a WhatsApp message response.
/// Contains information about a sent message such as its ID and status.
/// </summary>
public class MessageResultObject
{
    /// <summary>
    /// Gets or sets the unique identifier of the message.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the current status of the message (e.g., "sent", "delivered", "read").
    /// </summary>
    [JsonPropertyName("message_status")]
    public string MessageStatus { get; set; } = null!;
}