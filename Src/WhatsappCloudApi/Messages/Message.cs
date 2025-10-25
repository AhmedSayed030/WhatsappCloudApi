using WhatsappCloudApi.JsonConverters;

namespace WhatsappCloudApi.Messages;

/// <summary>
/// Abstract base class representing a WhatsApp message.
/// All specific message types derive from this class.
/// </summary>
/// <remarks>
/// Uses a custom JSON converter for serialization.
/// </remarks>
[JsonConverter(typeof(MessageJsonConverter))]
public abstract class Message(MessageType type)
{
    /// <summary>
    /// Gets the messaging product identifier.
    /// </summary>
    /// <value>Always returns "whatsapp".</value>
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct => "whatsapp";

    /// <summary>
    /// Gets the recipient type for the message.
    /// </summary>
    /// <value>Always returns "individual".</value>
    [JsonPropertyName("recipient_type")]
    public string RecipientType => "individual";

    /// <summary>
    /// Gets or sets the phone number of the message recipient.
    /// </summary>
    /// <value>The recipient's phone number in international format.</value>
    [JsonPropertyName("to")]
    public string To { get; set; } = null!;
    
    /// <summary>
    /// Gets the type of WhatsApp message.
    /// </summary>
    /// <value>The message type as defined in <see cref="MessageType"/>.</value>
    [JsonPropertyName("type")]
    public MessageType Type { get; init; } = type;
    
    /// <summary>
    /// Gets or sets the context object for the message.
    /// </summary>
    /// <value>Optional context information for the message.</value>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("context")]
    public ContextObject? Context { get; set; }
    
    /// <summary>
    /// Gets or sets the business opaque callback data.
    /// </summary>
    /// <value>Optional custom data that will be included in status callbacks.</value>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("biz_opaque_callback_data")]
    public string? BizOpaqueCallbackData { get; set; }
}