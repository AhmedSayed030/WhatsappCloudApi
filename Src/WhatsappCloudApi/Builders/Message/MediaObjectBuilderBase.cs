using WhatsappCloudApi.Messages.Objects.Contracts;

namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Base class for builders that create media object messages.
/// </summary>
/// <typeparam name="TBuilder">The specific builder type implementing this class.</typeparam>
/// <typeparam name="TMessage">The message type that includes media capabilities.</typeparam>
public abstract class MediaObjectBuilderBase<TBuilder, TMessage> : MessageBuilderBase<TBuilder, TMessage>
    where TBuilder : MediaObjectBuilderBase<TBuilder, TMessage>, new()
    where TMessage : Messages.Message, IMessageIncludesMedia, new()
{
    
    /// <summary>
    /// Gets the media object base for the specific media type.
    /// </summary>
    protected abstract MediaObjectBase MediaObjectBase { get; }

    /// <summary>
    /// Sets the media to be referenced by ID.
    /// </summary>
    /// <param name="id">The ID of the media to reference.</param>
    /// <returns>The builder instance for method chaining.</returns>
    public TBuilder Id(string id)
    {
        MediaObjectBase.Reference.Type = MediaReferenceType.Id;
        MediaObjectBase.Reference.Key = id;
        return (TBuilder)this;
    }
    
    /// <summary>
    /// Sets the media to be referenced by URL.
    /// </summary>
    /// <param name="imageUrl">The URL of the media to reference.</param>
    /// <returns>The builder instance for method chaining.</returns>
    public TBuilder Url(string imageUrl)
    {
        MediaObjectBase.Reference.Type = MediaReferenceType.Link;
        MediaObjectBase.Reference.Key = imageUrl;
        return (TBuilder)this;
    }    
}