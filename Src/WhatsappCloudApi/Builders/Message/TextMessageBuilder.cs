namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Builder for creating and configuring text messages for WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// This class follows the builder pattern to construct <see cref="TextMessage"/> objects
/// with a fluent interface.
/// </remarks>
public class TextMessageBuilder : MessageBuilderBase<TextMessageBuilder, TextMessage>
{
    /// <summary>
    /// Creates a new instance of the <see cref="TextMessageBuilder"/> class.
    /// </summary>
    /// <returns>A new <see cref="TextMessageBuilder"/> instance.</returns>
    public static TextMessageBuilder Create()
    {
        return new TextMessageBuilder();
    }

    /// <summary>
    /// Sets the body text content of the message.
    /// </summary>
    /// <param name="body">The text content to be sent in the message.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public TextMessageBuilder Body(string body)
    {
        Message.Text.Body = body;
        return this;
    }

    /// <summary>
    /// Configures whether URLs in the message should be previewed.
    /// </summary>
    /// <param name="previewUrl">When set to true, URLs in the message will generate a preview.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public TextMessageBuilder PreviewUrl(bool previewUrl)
    {
        Message.Text.PreviewUrl = previewUrl;
        return this;
    }
    
}