using WhatsappCloudApi.Messages.Objects.Contracts;

namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Base abstract class for builders that create media message objects with caption support.
/// </summary>
/// <typeparam name="TBuilder">The concrete builder type implementing this class.</typeparam>
/// <typeparam name="TMessage">The message type this builder creates.</typeparam>
public abstract class MediaObjectWithCaptionBuilderBase<TBuilder, TMessage> : MediaObjectBuilderBase<TBuilder, TMessage>
    where TBuilder : MediaObjectWithCaptionBuilderBase<TBuilder, TMessage>, new()
    where TMessage : Messages.Message, IMessageIncludesMedia, new()
{
    /// <summary>
    /// Gets the base media object used by the builder.
    /// </summary>
    protected override MediaObjectBase MediaObjectBase => MediaObjectWithCaption;
    
    /// <summary>
    /// Gets the media object with caption support.
    /// </summary>
    protected abstract MediaObjectWithCaption MediaObjectWithCaption { get; }
    
    /// <summary>
    /// Sets the caption for the media object.
    /// </summary>
    /// <param name="caption">The caption text to set.</param>
    /// <returns>The builder instance for method chaining.</returns>
    public TBuilder Caption(string caption)
    {
        MediaObjectWithCaption.Caption = caption;
        return (TBuilder)this;
    }
}