using FluentAssertions;
using WhatsappCloudApi.Builders.Message;
using WhatsappCloudApi.Messages.Types;

namespace WhatsappCloudApi.Tests.Builders;

public class VideoMessageBuilderTests
{
    [Fact]
    public void Create_ReturnsNewInstance()
    {
        // Act
        var builder = VideoMessageBuilder.Create();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<VideoMessageBuilder>();
    }
        
    [Fact]
    public void Caption_SetsVideoCaption()
    {
        // Arrange
        var caption = "Test video caption";
        var builder = VideoMessageBuilder.Create();
            
        // Act
        var result = builder.Caption(caption);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Video.Caption.Should().Be(caption);
    }
        
    [Fact]
    public void Id_SetsVideoId()
    {
        // Arrange
        var videoId = "123456789";
        var builder = VideoMessageBuilder.Create();
            
        // Act
        var result = builder.Id(videoId);
            
        // Assert
        result.Should().BeSameAs(builder); 
        var message = builder.Build();
        message.Video.Reference.Key.Should().Be(videoId);
        message.Video.Reference.Type.Should().Be(MediaReferenceType.Id);
    }
        
    [Fact]
    public void Url_SetsVideoUrl()
    {
        // Arrange
        var videoUrl = "https://example.com/video.mp4";
        var builder = VideoMessageBuilder.Create();
            
        // Act
        var result = builder.Url(videoUrl);
            
        // Assert
        result.Should().BeSameAs(builder); 
        var message = builder.Build();
        message.Video.Reference.Key.Should().Be(videoUrl);
        message.Video.Reference.Type.Should().Be(MediaReferenceType.Link);
    }
        
    [Fact]
    public void Build_WithAllProperties_ReturnsCompleteMessage()
    {
        // Arrange & Act
        var message = VideoMessageBuilder.Create()
            .To("1234567890")
            .Url("https://example.com/video.mp4")
            .Caption("Test caption")
            .Build();
            
        // Assert
        message.Should().NotBeNull();
        message.To.Should().Be("1234567890");
        message.Video.Reference.Key.Should().Be("https://example.com/video.mp4");
        message.Video.Reference.Type.Should().Be(MediaReferenceType.Link);
        message.Video.Caption.Should().Be("Test caption");
    }
}