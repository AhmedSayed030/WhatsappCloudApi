namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Builder class for creating audio messages in the WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// This builder provides a fluent interface to construct audio messages with their properties.
/// </remarks>
public class AudioMessageBuilder : MediaObjectWithCaptionBuilderBase<AudioMessageBuilder, AudioMessage>
{
    /// <summary>
    /// Gets the audio object associated with the message.
    /// </summary>
    protected override MediaObjectWithCaption MediaObjectWithCaption => Message.Audio;
    
    /// <summary>
    /// Creates a new instance of the <see cref="AudioMessageBuilder"/> class.
    /// </summary>
    /// <returns>A new instance of the audio message builder.</returns>
    public static AudioMessageBuilder Create()
    {
        return new AudioMessageBuilder();
    }
}