using WhatsappCloudApi.Builders.Message.TemplateMessage;

namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Static factory class providing methods for creating different types of WhatsApp message builders.
/// </summary>
public static class MessagesBuilder
{
    /// <summary>
    /// Creates a new template message builder.
    /// </summary>
    /// <returns>A new instance of <see cref="TemplateMessageBuilder"/>.</returns>
    public static TemplateMessageBuilder CreateTemplate() => TemplateMessageBuilder.Create();

    /// <summary>
    /// Creates a new text message builder.
    /// </summary>
    /// <returns>A new instance of <see cref="TextMessageBuilder"/>.</returns>
    public static TextMessageBuilder CreateText() => TextMessageBuilder.Create();
    
    /// <summary>
    /// Creates a new image message builder.
    /// </summary>
    /// <returns>A new instance of <see cref="ImageMessageBuilder"/>.</returns>
    public static ImageMessageBuilder CreateImag() => ImageMessageBuilder.Create();
    
    /// <summary>
    /// Creates a new video message builder.
    /// </summary>
    /// <returns>A new instance of <see cref="VideoMessageBuilder"/>.</returns>
    public static VideoMessageBuilder CreateVideo() => VideoMessageBuilder.Create();
    
    /// <summary>
    /// Creates a new audio message builder.
    /// </summary>
    /// <returns>A new instance of <see cref="AudioMessageBuilder"/>.</returns>
    public static AudioMessageBuilder CreateAudio() => AudioMessageBuilder.Create();
    
    /// <summary>
    /// Creates a new document message builder.
    /// </summary>
    /// <returns>A new instance of <see cref="DocumentMessageBuilder"/>.</returns>
    public static DocumentMessageBuilder CreateDocument() => DocumentMessageBuilder.Create();
    
    /// <summary>
    /// Creates a new location message builder.
    /// </summary>
    /// <returns>A new instance of <see cref="LocationMessageBuilder"/>.</returns>
    public static LocationMessageBuilder CreateLocation() => LocationMessageBuilder.Create();
    
    /// <summary>
    /// Creates a new reaction message builder.
    /// </summary>
    /// <returns>A new instance of <see cref="ReactionMessageBuilder"/>.</returns>
    public static ReactionMessageBuilder CreateReaction() => ReactionMessageBuilder.Create();
    
    /// <summary>
    /// Creates a new sticker message builder.
    /// </summary>
    /// <returns>A new instance of <see cref="StickerMessageBuilder"/>.</returns>
    public static StickerMessageBuilder CreateSticker() => StickerMessageBuilder.Create();
}