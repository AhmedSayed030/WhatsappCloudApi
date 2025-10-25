namespace WhatsappCloudApi.Messages.Types;

/// <summary>
/// Represents the various types of messages supported by the WhatsApp Cloud API.
/// This enum is used to specify the message type when sending messages through the API.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum MessageType
{
    /// <summary>
    /// Template message type used for sending pre-approved message templates.
    /// </summary>
    [JsonStringEnumMemberName("template")]
    Template,
    
    /// <summary>
    /// Text message type used for sending simple text-based messages.
    /// </summary>
    [JsonStringEnumMemberName("text")]
    Text,
    
    /// <summary>
    /// Image message type used for sending image files.
    /// </summary>
    [JsonStringEnumMemberName("image")]
    Image,
    
    /// <summary>
    /// Audio message type used for sending audio files.
    /// </summary>
    [JsonStringEnumMemberName("audio")]
    Audio,
    
    /// <summary>
    /// Video message type used for sending video files.
    /// </summary>
    [JsonStringEnumMemberName("video")]
    Video,
    
    /// <summary>
    /// Document message type used for sending document files.
    /// </summary>
    [JsonStringEnumMemberName("document")]
    Document,
    
    /// <summary>
    /// Location message type used for sending geographical location data.
    /// </summary>
    [JsonStringEnumMemberName("location")]
    Location,
    
    /// <summary>
    /// Reaction message type used for sending reactions to previous messages.
    /// </summary>
    [JsonStringEnumMemberName("reaction")]
    Reaction,
    
    /// <summary>
    /// Sticker message type used for sending sticker images.
    /// </summary>
    [JsonStringEnumMemberName("sticker")]
    Sticker,
    
    /// <summary>
    /// Contact message type used for sending contact information.
    /// </summary>
    [JsonStringEnumMemberName("contact")]
    Contact,
    
    /// <summary>
    /// Interactive message type used for sending interactive components like buttons and lists.
    /// </summary>
    [JsonStringEnumMemberName("interactive")]
    Interactive
}