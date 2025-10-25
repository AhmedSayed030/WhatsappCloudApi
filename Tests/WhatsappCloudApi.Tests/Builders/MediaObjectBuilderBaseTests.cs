

using FluentAssertions;
using WhatsappCloudApi.Builders.Message;
using WhatsappCloudApi.Messages;
using WhatsappCloudApi.Messages.Objects;
using WhatsappCloudApi.Messages.Objects.Contracts;
using WhatsappCloudApi.Messages.Types;

namespace WhatsappCloudApi.Tests.Builders;

    
public class MediaObjectBuilderBaseTests
{
    private class TestMediaObjectBuilder : MediaObjectBuilderBase<TestMediaObjectBuilder, TestMediaMessage>
    {
        public MediaObjectBase MediaObject { get; } = new();
        protected override MediaObjectBase MediaObjectBase => MediaObject;
        
        public static TestMediaObjectBuilder Create() => new();
    }
    
    private class TestMediaMessage : Message, IMessageIncludesMedia
    {
        public TestMediaMessage() : base(MessageType.Image) {}
    }
    
    [Fact]
    public void Id_SetsIdReference()
    {
        // Arrange
        var builder = TestMediaObjectBuilder.Create();
        var mediaId = "1234567890";
            
        // Act
        var result = builder.Id(mediaId);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.MediaObject.Reference.Type.Should().Be(MediaReferenceType.Id);
        builder.MediaObject.Reference.Key.Should().Be(mediaId);
    }
        
    [Fact]
    public void Url_SetsLinkReference()
    {
        // Arrange
        var builder = TestMediaObjectBuilder.Create();
        var mediaUrl = "https://example.com/image.jpg";
            
        // Act
        var result = builder.Url(mediaUrl);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.MediaObject.Reference.Type.Should().Be(MediaReferenceType.Link);
        builder.MediaObject.Reference.Key.Should().Be(mediaUrl);
    }
}