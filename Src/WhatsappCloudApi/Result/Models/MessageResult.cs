namespace WhatsappCloudApi.Result.Models;

/// <summary>
/// Represents the result of a WhatsApp Cloud API message operation.
/// Contains information about the messaging product, contacts, and messages.
/// </summary>
public class MessageResult : ISuccessResult
{
    /// <summary>
    /// Gets or initializes the messaging product identifier.
    /// </summary>
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; init; } = null!;
    
    /// <summary>
    /// Gets or initializes the list of contacts involved in the message operation.
    /// </summary>
    [JsonPropertyName("contacts")]
    public List<ContactResultObject> Contacts { get; init; } = [];
    
    /// <summary>
    /// Gets or initializes the list of messages that were processed during the operation.
    /// </summary>
    [JsonPropertyName("messages")]
    public List<MessageResultObject> Messages { get; init; } = [];
}