using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using WhatsappCloudApi.Builders.Message;
using WhatsappCloudApi.Messages;
using WhatsappCloudApi.Messages.Objects;
using WhatsappCloudApi.Messages.Objects.Contracts;
using WhatsappCloudApi.Messages.Types;
using Message = WhatsappCloudApi.Messages.Message;

namespace WhatsappCloudApi.Tests.Builders;

public class MediaObjectWithCaptionBuilderBaseTests
{
    private class TestMediaObjectWithCaptionBuilder : MediaObjectWithCaptionBuilderBase<
        TestMediaObjectWithCaptionBuilder, TestMediaWithCaptionMessage>
    {
        public MediaObjectWithCaption MediaObject { get; } = new();
        protected override MediaObjectWithCaption MediaObjectWithCaption => MediaObject;

        public static TestMediaObjectWithCaptionBuilder Create() => new();
    }

    private class TestMediaWithCaptionMessage : Message, IMessageIncludesMedia
    {
        public TestMediaWithCaptionMessage() : base(MessageType.Image)
        {
        }
    }

    [Fact]
    public void Caption_SetsCaption()
    {
        // Arrange
        var builder = TestMediaObjectWithCaptionBuilder.Create();
        var caption = "This is a test caption";

        // Act
        var result = builder.Caption(caption);

        // Assert
        result.Should().BeSameAs(builder); 
        builder.MediaObject.Caption.Should().Be(caption);
    }

    [Fact]
    public void Id_InheritedFromBase_SetsIdReference()
    {
        // Arrange
        var builder = TestMediaObjectWithCaptionBuilder.Create();
        var mediaId = "1234567890";

        // Act
        var result = builder.Id(mediaId);

        // Assert
        result.Should().BeSameAs(builder); 
        builder.MediaObject.Reference.Type.Should().Be(MediaReferenceType.Id);
        builder.MediaObject.Reference.Key.Should().Be(mediaId);
    }

    [Fact]
    public void Url_InheritedFromBase_SetsLinkReference()
    {
        // Arrange
        var builder = TestMediaObjectWithCaptionBuilder.Create();
        var mediaUrl = "https://example.com/image.jpg";

        // Act
        var result = builder.Url(mediaUrl);

        // Assert
        result.Should().BeSameAs(builder); 
        builder.MediaObject.Reference.Type.Should().Be(MediaReferenceType.Link);
        builder.MediaObject.Reference.Key.Should().Be(mediaUrl);
    }
}