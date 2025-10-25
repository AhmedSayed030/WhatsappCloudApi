using WhatsappCloudApi.Builders.Message;
using FluentAssertions;
namespace WhatsappCloudApi.Tests.Builders;

public class TextMessageBuilderTests
{
    [Fact]
    public void Create_ReturnsNewInstance()
    {
        // Act
        var builder = TextMessageBuilder.Create();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<TextMessageBuilder>();
    }
        
    [Fact]
    public void Body_SetsMessageBody()
    {
        // Arrange
        var messageBody = "Hello, world!";
        var builder = TextMessageBuilder.Create();
            
        // Act
        var result = builder.Body(messageBody);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Text.Body.Should().Be(messageBody);
    }
        
    [Fact]
    public void PreviewUrl_SetsPreviewUrlFlag()
    {
        // Arrange
        var builder = TextMessageBuilder.Create();
            
        // Act
        var result = builder.PreviewUrl(true);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Text.PreviewUrl.Should().BeTrue();
            
        // Test setting to false
        builder.PreviewUrl(false);
        builder.Build().Text.PreviewUrl.Should().BeFalse();
    }
        
    [Fact]
    public void Build_WithAllProperties_ReturnsCompleteMessage()
    {
        // Arrange & Act
        var message = TextMessageBuilder.Create()
            .To("1234567890")
            .Body("Test message")
            .PreviewUrl(true)
            .Build();
            
        // Assert
        message.Should().NotBeNull();
        message.To.Should().Be("1234567890");
        message.Text.Body.Should().Be("Test message");
        message.Text.PreviewUrl.Should().BeTrue();
    }
}