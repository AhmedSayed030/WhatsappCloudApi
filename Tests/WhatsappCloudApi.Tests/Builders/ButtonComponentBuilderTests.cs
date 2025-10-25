using FluentAssertions;
using Moq;
using WhatsappCloudApi.Builders.Message.TemplateMessage;
using WhatsappCloudApi.Messages.Objects.Components;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;
using WhatsappCloudApi.Messages.Types;

namespace WhatsappCloudApi.Tests.Builders;

public class ButtonComponentBuilderTests
{
    [Fact]
    public void AddParameter_AddsParameterToButtonComponent()
    {
        // Arrange
        var templateBuilder = TemplateMessageBuilder.Create();
        var buttonBuilder = templateBuilder.AddButtonComponent();
        var mockParameter = new Mock<IButtonParameter>().Object;
            
        // Act
        var result = buttonBuilder.AddParameter(mockParameter);
            
        // Assert
        result.Should().BeSameAs(buttonBuilder);
            
        // Verify parameter was added to the component
        var message = templateBuilder.Build();
        var buttonComponent = message.Template.Components.Find(c => c is ButtonComponent) as ButtonComponent;
        buttonComponent.Should().NotBeNull();
        buttonComponent.Parameters.Should().Contain(mockParameter);
    }
        
    [Fact]
    public void SubType_SetsButtonComponentSubType()
    {
        // Arrange
        var templateBuilder = TemplateMessageBuilder.Create();
        var buttonBuilder = templateBuilder.AddButtonComponent();
        var subType = ComponentSubType.QuickReply;
            
        // Act
        var result = buttonBuilder.SubType(subType);
            
        // Assert
        result.Should().BeSameAs(buttonBuilder);
            
        // Verify subType was set
        var message = templateBuilder.Build();
        var buttonComponent = message.Template.Components.Find(c => c is ButtonComponent) as ButtonComponent;
        buttonComponent.Should().NotBeNull();
        buttonComponent.SubType.Should().Be(subType);
    }
        
    [Fact]
    public void Index_SetsButtonComponentIndex()
    {
        // Arrange
        var templateBuilder = TemplateMessageBuilder.Create();
        var buttonBuilder = templateBuilder.AddButtonComponent();
        var index = 2;
            
        // Act
        var result = buttonBuilder.Index(index);
            
        // Assert
        result.Should().BeSameAs(buttonBuilder);
            
        // Verify index was set
        var message = templateBuilder.Build();
        var buttonComponent = message.Template.Components.Find(c => c is ButtonComponent) as ButtonComponent;
        buttonComponent.Should().NotBeNull();
        buttonComponent.Index.Should().Be(index);
    }
        
    [Fact]
    public void Done_ReturnsTemplateBuilder()
    {
        // Arrange
        var templateBuilder = TemplateMessageBuilder.Create();
        var buttonBuilder = templateBuilder.AddButtonComponent();
            
        // Act
        var result = buttonBuilder.Done();
            
        // Assert
        result.Should().BeSameAs(templateBuilder);
    }
}