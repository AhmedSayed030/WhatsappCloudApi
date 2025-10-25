using FluentAssertions;
using Moq;
using WhatsappCloudApi.Builders.Message.TemplateMessage;
using WhatsappCloudApi.Messages.Objects.Components;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Tests.Builders;

public class BodyComponentBuilderTests
{
    [Fact]
    public void AddParameter_AddsParameterToBodyComponent()
    {
        // Arrange
        var templateBuilder = TemplateMessageBuilder.Create();
        var bodyBuilder = templateBuilder.BodyComponent();
        var mockParameter = new Mock<IBodyParameter>().Object;
            
        // Act
        var result = bodyBuilder.AddParameter(mockParameter);
            
        // Assert
        result.Should().BeSameAs(bodyBuilder); 
            
        // Verify parameter was added to the component
        var message = templateBuilder.Build();
        var bodyComponent = message.Template.Components.Find(c => c is BodyComponent) as BodyComponent;
        bodyComponent.Should().NotBeNull();
        bodyComponent.Parameters.Should().Contain(mockParameter);
    }
        
    [Fact]
    public void Done_ReturnsTemplateBuilder()
    {
        // Arrange
        var templateBuilder = TemplateMessageBuilder.Create();
        var bodyBuilder = templateBuilder.BodyComponent();
            
        // Act
        var result = bodyBuilder.Done();
            
        // Assert
        result.Should().BeSameAs(templateBuilder);
    }
}