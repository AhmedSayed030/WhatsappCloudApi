namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Builder class for creating document messages for WhatsApp Cloud API.
/// </summary>
public class DocumentMessageBuilder : MediaObjectWithCaptionBuilderBase<DocumentMessageBuilder, DocumentMessage>
{
    /// <summary>
    /// Gets the document object from the message for configuration.
    /// </summary>
    protected override MediaObjectWithCaption MediaObjectWithCaption => Message.Document;
    
    /// <summary>
    /// Creates a new instance of the DocumentMessageBuilder.
    /// </summary>
    /// <returns>A new DocumentMessageBuilder instance.</returns>
    public static DocumentMessageBuilder Create()
    {
        return new DocumentMessageBuilder();
    }
    
    /// <summary>
    /// Sets the filename for the document message.
    /// </summary>
    /// <param name="filename">The filename to set for the document.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public DocumentMessageBuilder Filename(string filename)
    {
        Message.Document.Filename = filename;
        return this;
    }
}