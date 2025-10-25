namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Base abstract class for WhatsApp message builders following the builder pattern.
/// </summary>
/// <typeparam name="T">The derived builder type for method chaining</typeparam>
/// <typeparam name="TBuild">The message type being constructed</typeparam>
public abstract class MessageBuilderBase<T, TBuild> 
    where T : MessageBuilderBase<T, TBuild>
    where TBuild : Messages.Message, new()
{
    /// <summary>
    /// Gets the message instance being configured by this builder.
    /// </summary>
    protected TBuild Message { get; } = new();
    /// <summary>
    /// Sets the recipient phone number for the message.
    /// </summary>
    /// <param name="phone">The recipient's phone number in international format</param>
    /// <returns>The builder instance for method chaining</returns>
    public T To(string phone)
    {
        Message.To = phone;
        return (T)this;
    }
    
    /// <summary>
    /// Sets the message as a reply to an existing message.
    /// </summary>
    /// <param name="messageId">The ID of the message being replied to</param>
    /// <returns>The builder instance for method chaining</returns>
    public T ReplyingTo(string messageId)
    {
        Message.Context = new ContextObject
        {
            MessageId = messageId
        };
        return (T)this;
    }
    
    /// <summary>
    /// Sets the opaque callback data for business messaging.
    /// </summary>
    /// <param name="bizOpaqueCallbackData">Custom data that will be returned in the webhook</param>
    /// <returns>The builder instance for method chaining</returns>
    public T BizOpaqueCallbackData(string bizOpaqueCallbackData)
    {
        Message.BizOpaqueCallbackData = bizOpaqueCallbackData;
        return (T)this;
    }
    
    /// <summary>
    /// Builds and returns the configured message.
    /// </summary>
    /// <returns>The fully configured message instance</returns>
    public TBuild Build()
    {
        return Message;
    }
}