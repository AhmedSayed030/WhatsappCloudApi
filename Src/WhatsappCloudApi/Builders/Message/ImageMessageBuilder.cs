namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Builder class for creating image messages to be sent through WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// This class follows the builder pattern for constructing image messages with optional captions.
/// </remarks>
public class ImageMessageBuilder : MediaObjectWithCaptionBuilderBase<ImageMessageBuilder, ImageMessage>
{
    /// <summary>
    /// Gets the media object with caption for image messages.
    /// </summary>
    protected override MediaObjectWithCaption MediaObjectWithCaption => Message.Image;
    
    /// <summary>
    /// Creates a new instance of the ImageMessageBuilder.
    /// </summary>
    /// <returns>A new instance of ImageMessageBuilder.</returns>
    public static ImageMessageBuilder Create()
    {
        return new ImageMessageBuilder();
    }
}