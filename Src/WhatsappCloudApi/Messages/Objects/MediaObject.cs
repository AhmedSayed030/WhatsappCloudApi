namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Base class for media objects in WhatsApp Cloud API.
/// Provides common properties for media-related message types.
/// </summary>
public class MediaObjectBase
{
    /// <summary>
    /// Gets or initializes the reference to the media content.
    /// This property holds information about the media being sent or received.
    /// </summary>
    public MediaReference.MediaReference Reference { get; init; } = new();
}