namespace WhatsappCloudApi.Messages.Objects.MediaReference;

/// <summary>
/// Represents a reference to a media item in the WhatsApp Cloud API.
/// This class is used to identify and reference media assets in messages.
/// </summary>
public class MediaReference
{
    /// <summary>
    /// Gets or sets the unique identifier for the media resource.
    /// </summary>
    public string Key { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the type of media being referenced.
    /// </summary>
    public MediaReferenceType Type { get; set; }
}