namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents a media object that can include an optional caption.
/// This class extends MediaObjectBase by adding caption support.
/// </summary>
public class MediaObjectWithCaption : MediaObjectBase
{
    /// <summary>
    /// Gets or sets the caption text for the media.
    /// This property will be excluded from JSON serialization when null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("caption")]
    public string? Caption { get; set; }
    
}