namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Builder class for creating sticker messages for WhatsApp Cloud API.
/// </summary>
/// <typeparam name="StickerMessageBuilder">The builder type for method chaining.</typeparam>
/// <typeparam name="StickerMessage">The type of message this builder creates.</typeparam>
public class StickerMessageBuilder : MediaObjectBuilderBase<StickerMessageBuilder, StickerMessage>
{
    /// <summary>
    /// Gets the media object base for the sticker message.
    /// </summary>
    protected override MediaObjectBase MediaObjectBase => Message.Sticker;

    /// <summary>
    /// Creates a new instance of the <see cref="StickerMessageBuilder"/> class.
    /// </summary>
    /// <returns>A new instance of <see cref="StickerMessageBuilder"/>.</returns>
    public static StickerMessageBuilder Create()
    {
        return new StickerMessageBuilder();
    }
}