using FluentAssertions;
using WhatsappCloudApi.Builders.Message.TemplateMessage;

namespace WhatsappCloudApi.Tests.Builders;

public class ComponentBuilderBaseTests
{
    private class TestComponentBuilder : ComponentBuilderBase<TestComponentBuilder>
    {
        public TestComponentBuilder(TemplateMessageBuilder templateMessageBuilder) 
            : base(templateMessageBuilder)
        {
        }
        
        public static TestComponentBuilder Create(TemplateMessageBuilder templateMessageBuilder) =>
            new(templateMessageBuilder);
    }
    
    [Fact]
    public void Done_ReturnsTemplateMessageBuilder()
    {
        // Arrange
        var templateBuilder = TemplateMessageBuilder.Create();
        var componentBuilder = TestComponentBuilder.Create(templateBuilder);
            
        // Act
        var result = componentBuilder.Done();
            
        // Assert
        result.Should().BeSameAs(templateBuilder);
    }
}