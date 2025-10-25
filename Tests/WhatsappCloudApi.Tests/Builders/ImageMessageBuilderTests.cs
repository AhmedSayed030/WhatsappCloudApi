using WhatsappCloudApi.Builders.Message;
using WhatsappCloudApi.Messages.Types;
using FluentAssertions;

namespace WhatsappCloudApi.Tests.Builders;

public class ImageMessageBuilderTests
{
    [Fact]
    public void Create_ReturnsNewInstance()
    {
        // Act
        var builder = ImageMessageBuilder.Create();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<ImageMessageBuilder>();
    }
        
    [Fact]
    public void Caption_SetsImageCaption()
    {
        // Arrange
        var caption = "Test image caption";
        var builder = ImageMessageBuilder.Create();
            
        // Act
        var result = builder.Caption(caption);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Image.Caption.Should().Be(caption);
    }
        
    [Fact]
    public void Id_SetsImageId()
    {
        // Arrange
        var imageId = "123456789";
        var builder = ImageMessageBuilder.Create();
            
        // Act
        var result = builder.Id(imageId);
            
        // Assert
        result.Should().BeSameAs(builder); 
        var message = builder.Build();
        message.Image.Reference.Key.Should().Be(imageId);
        message.Image.Reference.Type.Should().Be(MediaReferenceType.Id);
    }
        
    [Fact]
    public void Url_SetsImageUrl()
    {
        // Arrange
        var imageUrl = "https://example.com/image.jpg";
        var builder = ImageMessageBuilder.Create();
            
        // Act
        var result = builder.Url(imageUrl);
            
        // Assert
        result.Should().BeSameAs(builder); 
        var message = builder.Build();
        message.Image.Reference.Key.Should().Be(imageUrl);
        message.Image.Reference.Type.Should().Be(MediaReferenceType.Link);
    }
        
    [Fact]
    public void Build_WithAllProperties_ReturnsCompleteMessage()
    {
        // Arrange & Act
        var message = ImageMessageBuilder.Create()
            .To("1234567890")
            .Url("https://example.com/image.jpg")
            .Caption("Test caption")
            .Build();
            
        // Assert
        message.Should().NotBeNull();
        message.To.Should().Be("1234567890");
        message.Image.Reference.Key.Should().Be("https://example.com/image.jpg");
        message.Image.Reference.Type.Should().Be(MediaReferenceType.Link);
        message.Image.Caption.Should().Be("Test caption");
    }
}