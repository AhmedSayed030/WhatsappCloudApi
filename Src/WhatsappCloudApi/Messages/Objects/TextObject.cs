namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents a text message object used for WhatsApp Cloud API.
/// This class contains properties necessary for sending a text message.
/// </summary>
public class TextObject
{
    /// <summary>
    /// Gets or sets the text content of the message.
    /// </summary>
    [JsonPropertyName("body")]
    public string Body { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets whether URLs in the text message should be previewed.
    /// When set to true, URLs in the message will display a preview.
    /// </summary>
    [JsonPropertyName("preview_url")]
    public bool PreviewUrl { get; set; }
}