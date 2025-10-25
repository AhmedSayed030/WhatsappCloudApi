using FluentAssertions;
using WhatsappCloudApi.Builders.Message;
using WhatsappCloudApi.Builders.Message.TemplateMessage;

namespace WhatsappCloudApi.Tests.Builders;

public class MessagesBuilderTests
{
    [Fact]
    public void CreateTemplate_ReturnsTemplateMessageBuilder()
    {
        // Act
        var builder = MessagesBuilder.CreateTemplate();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<TemplateMessageBuilder>();
    }
        
    [Fact]
    public void CreateText_ReturnsTextMessageBuilder()
    {
        // Act
        var builder = MessagesBuilder.CreateText();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<TextMessageBuilder>();
    }
        
    [Fact]
    public void CreateImag_ReturnsImageMessageBuilder()
    {
        // Act
        var builder = MessagesBuilder.CreateImag();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<ImageMessageBuilder>();
    }
        
    [Fact]
    public void CreateVideo_ReturnsVideoMessageBuilder()
    {
        // Act
        var builder = MessagesBuilder.CreateVideo();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<VideoMessageBuilder>();
    }
        
    [Fact]
    public void CreateAudio_ReturnsAudioMessageBuilder()
    {
        // Act
        var builder = MessagesBuilder.CreateAudio();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<AudioMessageBuilder>();
    }
        
    [Fact]
    public void CreateDocument_ReturnsDocumentMessageBuilder()
    {
        // Act
        var builder = MessagesBuilder.CreateDocument();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<DocumentMessageBuilder>();
    }
        
    [Fact]
    public void CreateLocation_ReturnsLocationMessageBuilder()
    {
        // Act
        var builder = MessagesBuilder.CreateLocation();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<LocationMessageBuilder>();
    }
        
    [Fact]
    public void CreateReaction_ReturnsReactionMessageBuilder()
    {
        // Act
        var builder = MessagesBuilder.CreateReaction();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<ReactionMessageBuilder>();
    }
        
    [Fact]
    public void CreateSticker_ReturnsStickerMessageBuilder()
    {
        // Act
        var builder = MessagesBuilder.CreateSticker();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<StickerMessageBuilder>();
    }
}