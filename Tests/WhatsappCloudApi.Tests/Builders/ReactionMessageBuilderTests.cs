using FluentAssertions;
using WhatsappCloudApi.Builders.Message;

namespace WhatsappCloudApi.Tests.Builders;

public class ReactionMessageBuilderTests
{
    [Fact]
    public void Create_ReturnsNewInstance()
    {
        // Act
        var builder = ReactionMessageBuilder.Create();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<ReactionMessageBuilder>();
    }
        
    [Fact]
    public void MessageId_SetsReactionMessageId()
    {
        // Arrange
        var messageId = "original_message_123";
        var builder = ReactionMessageBuilder.Create();
            
        // Act
        var result = builder.MessageId(messageId);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Reaction.MessageId.Should().Be(messageId);
    }
        
    [Fact]
    public void Emoji_SetsReactionEmoji()
    {
        // Arrange
        var emoji = "👍";
        var builder = ReactionMessageBuilder.Create();
            
        // Act
        var result = builder.Emoji(emoji);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Reaction.Emoji.Should().Be(emoji);
    }
        
    [Fact]
    public void Build_WithAllProperties_ReturnsCompleteMessage()
    {
        // Arrange & Act
        var message = ReactionMessageBuilder.Create()
            .To("1234567890")
            .MessageId("original_message_123")
            .Emoji("👍")
            .Build();
            
        // Assert
        message.Should().NotBeNull();
        message.To.Should().Be("1234567890");
        message.Reaction.MessageId.Should().Be("original_message_123");
        message.Reaction.Emoji.Should().Be("👍");
    }
}