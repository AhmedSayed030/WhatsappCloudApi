namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Builder class for creating reaction messages in WhatsApp Cloud API.
/// Provides a fluent interface for constructing <see cref="ReactionMessage"/> objects.
/// </summary>
public class ReactionMessageBuilder : MessageBuilderBase<ReactionMessageBuilder, ReactionMessage>
{
    /// <summary>
    /// Creates a new instance of <see cref="ReactionMessageBuilder"/>.
    /// </summary>
    /// <returns>A new instance of the reaction message builder.</returns>
    public static ReactionMessageBuilder Create()
    {
        return new ReactionMessageBuilder();
    }

    /// <summary>
    /// Sets the ID of the message being reacted to.
    /// </summary>
    /// <param name="messageId">The ID of the message to react to.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public ReactionMessageBuilder MessageId(string messageId)
    {
        Message.Reaction.MessageId = messageId;
        return this;
    }
    
    /// <summary>
    /// Sets the emoji to use for the reaction.
    /// </summary>
    /// <param name="emoji">The emoji string to use in the reaction.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public ReactionMessageBuilder Emoji(string emoji)
    {
        Message.Reaction.Emoji = emoji;
        return this;
    }
}