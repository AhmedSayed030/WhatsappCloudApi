using FluentAssertions;
using Moq;
using WhatsappCloudApi.Builders.Message.TemplateMessage;
using WhatsappCloudApi.Messages.Objects.Components;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Tests.Builders;

public class HeaderComponentBuilderTests
{
    [Fact]
    public void AddParameter_AddsParameterToHeaderComponent()
    {
        // Arrange
        var templateBuilder = TemplateMessageBuilder.Create();
        var headerBuilder = templateBuilder.HeaderComponent();
        var mockParameter = new Mock<IHeaderParameter>().Object;

        // Act
        var result = headerBuilder.AddParameter(mockParameter);

        // Assert
        result.Should().BeSameAs(headerBuilder);

        // Verify parameter was added to the component
        var message = templateBuilder.Build();
        var headerComponent = message.Template.Components.Find(c => c is HeaderComponent) as HeaderComponent;
        headerComponent.Should().NotBeNull();
        headerComponent.Parameters.Should().Contain(mockParameter);
    }

    [Fact]
    public void Done_ReturnsTemplateBuilder()
    {
        // Arrange
        var templateBuilder = TemplateMessageBuilder.Create();
        var headerBuilder = templateBuilder.HeaderComponent();

        // Act
        var result = headerBuilder.Done();

        // Assert
        result.Should().BeSameAs(templateBuilder);
    }
}