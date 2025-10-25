using FluentAssertions;
using WhatsappCloudApi.Builders.Message;
using WhatsappCloudApi.Messages.Types;

namespace WhatsappCloudApi.Tests.Builders;

public class StickerMessageBuilderTests
{
    [Fact]
    public void Create_ReturnsNewInstance()
    {
        // Act
        var builder = StickerMessageBuilder.Create();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<StickerMessageBuilder>();
    }
        
    [Fact]
    public void Id_SetsStickerIdReference()
    {
        // Arrange
        var builder = StickerMessageBuilder.Create();
        var stickerId = "1234567890";
            
        // Act
        var result = builder.Id(stickerId);
            
        // Assert
        result.Should().BeSameAs(builder); 
        var message = builder.Build();
        message.Sticker.Reference.Key.Should().Be(stickerId);
        message.Sticker.Reference.Type.Should().Be(MediaReferenceType.Id);
    }
        
    [Fact]
    public void Url_SetsStickerUrlReference()
    {
        // Arrange
        var builder = StickerMessageBuilder.Create();
        var stickerUrl = "https://example.com/sticker.webp";
            
        // Act
        var result = builder.Url(stickerUrl);
            
        // Assert
        result.Should().BeSameAs(builder); 
        var message = builder.Build();
        message.Sticker.Reference.Key.Should().Be(stickerUrl);
        message.Sticker.Reference.Type.Should().Be(MediaReferenceType.Link);
    }
        
    [Fact]
    public void Build_WithAllProperties_ReturnsCompleteMessage()
    {
        // Arrange & Act
        var message = StickerMessageBuilder.Create()
            .To("1234567890")
            .Url("https://example.com/sticker.webp")
            .Build();
            
        // Assert
        message.Should().NotBeNull();
        message.To.Should().Be("1234567890");
        message.Sticker.Reference.Key.Should().Be("https://example.com/sticker.webp");
        message.Sticker.Reference.Type.Should().Be(MediaReferenceType.Link);
    }
}