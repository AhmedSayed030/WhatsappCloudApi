

/// <summary>
/// Contains builder classes for creating different types of Whatsapp message objects.
/// </summary>
namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Builder class for creating video messages for WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// This builder provides a fluent interface for constructing video message objects
/// with properties like caption, media link, or media ID.
/// </remarks>
public class VideoMessageBuilder : MediaObjectWithCaptionBuilderBase<VideoMessageBuilder, VideoMessage>
{
    /// <summary>
    /// Gets the underlying video media object with caption functionality.
    /// </summary>
    protected override MediaObjectWithCaption MediaObjectWithCaption => Message.Video;

    /// <summary>
    /// Initializes a new instance of the <see cref="VideoMessageBuilder"/> class.
    /// </summary>
    public VideoMessageBuilder()
    {
        Message.Video = new VideoObject();
    }
    
    /// <summary>
    /// Creates a new instance of the <see cref="VideoMessageBuilder"/> class.
    /// </summary>
    /// <returns>A new video message builder instance.</returns>
    public static VideoMessageBuilder Create()
    {
        return new VideoMessageBuilder();
    }
}