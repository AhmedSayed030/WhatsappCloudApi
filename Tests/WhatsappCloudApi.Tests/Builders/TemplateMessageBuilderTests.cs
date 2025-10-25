using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.ObjectModel;
using WhatsappCloudApi.Builders.Message.TemplateMessage;
using WhatsappCloudApi.Messages.Objects.Components;
using WhatsappCloudApi.Messages.Types;
using MessageType = WhatsappCloudApi.Messages.Types.MessageType;

namespace WhatsappCloudApi.Tests.Builders;

public class TemplateMessageBuilderTests
{
    [Fact]
    public void Create_ReturnsNewInstance()
    {
        // Act
        var builder = TemplateMessageBuilder.Create();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<TemplateMessageBuilder>();
    }
        
    [Fact]
    public void Name_SetsTemplateName()
    {
        // Arrange
        var templateName = "sample_template";
        var builder = TemplateMessageBuilder.Create();
            
        // Act
        var result = builder.Name(templateName);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Template.Name.Should().Be(templateName);
    }
        
    [Fact]
    public void Language_SetsTemplateLanguage()
    {
        // Arrange
        var language = "en_US";
        var builder = TemplateMessageBuilder.Create();
            
        // Act
        var result = builder.Language(language);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Template.Language.Code.Should().Be(language);
    }
        
    [Fact]
    public void Namespace_SetsTemplateNamespace()
    {
        // Arrange
        var templateNamespace = "my_namespace";
        var builder = TemplateMessageBuilder.Create();
            
        // Act
        var result = builder.Namespace(templateNamespace);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Template.Namespace.Should().Be(templateNamespace);
    }
        
    [Fact]
    public void HeaderComponent_WhenNoExistingComponent_CreatesNewHeaderComponent()
    {
        // Arrange
        var builder = TemplateMessageBuilder.Create();
            
        // Act
        var headerBuilder = builder.HeaderComponent();
            
        // Assert
        headerBuilder.Should().NotBeNull();
        var message = builder.Build();
        var headerComponent = message.Template.Components.FirstOrDefault(c => c.Type == ComponentType.Header);
        headerComponent.Should().NotBeNull();
        headerComponent.Should().BeOfType<HeaderComponent>();
    }
        
    [Fact]
    public void HeaderComponent_WhenExistingComponent_ReturnsBuilderForExistingComponent()
    {
        // Arrange
        var builder = TemplateMessageBuilder.Create();
            
        // Act
        var secondHeaderBuilder = builder.HeaderComponent();
            
        // Assert
        secondHeaderBuilder.Should().NotBeNull();
        var message = builder.Build();
        var headerComponents = message.Template.Components.Count(c => c.Type == ComponentType.Header);
        headerComponents.Should().Be(1); 
    }
        
    [Fact]
    public void BodyComponent_WhenNoExistingComponent_CreatesNewBodyComponent()
    {
        // Arrange
        var builder = TemplateMessageBuilder.Create();
            
        // Act
        var bodyBuilder = builder.BodyComponent();
            
        // Assert
        bodyBuilder.Should().NotBeNull();
        var message = builder.Build();
        var bodyComponent = message.Template.Components.FirstOrDefault(c => c.Type == ComponentType.Body);
        bodyComponent.Should().NotBeNull();
        bodyComponent.Should().BeOfType<BodyComponent>();
    }
        
    [Fact]
    public void BodyComponent_WhenExistingComponent_ReturnsBuilderForExistingComponent()
    {
        // Arrange
        var builder = TemplateMessageBuilder.Create();
            
        // Act
        var secondBodyBuilder = builder.BodyComponent();
            
        // Assert
        secondBodyBuilder.Should().NotBeNull();
        var message = builder.Build();
        var bodyComponents = message.Template.Components.Count(c => c.Type == ComponentType.Body);
        bodyComponents.Should().Be(1);
    }
        
    [Fact]
    public void AddButtonComponent_AlwaysCreatesNewButtonComponent()
    {
        // Arrange
        var builder = TemplateMessageBuilder.Create();
            
        // Act
        var buttonBuilder1 = builder.AddButtonComponent();
        var buttonBuilder2 = builder.AddButtonComponent();
            
        // Assert
        buttonBuilder1.Should().NotBeNull();
        buttonBuilder2.Should().NotBeNull();
        var message = builder.Build();
        var buttonComponents = message.Template.Components.Count(c => c.Type == ComponentType.Button);
        buttonComponents.Should().Be(2); // Verifies two button components were created
    }
        
    [Fact]
    public void Build_WithAllTemplateProperties_ReturnsCompleteTemplateMessage()
    {
        // Arrange & Act
        var message = TemplateMessageBuilder.Create()
            .To("1234567890")
            .Name("test_template")
            .Language("en_US")
            .Namespace("test_namespace")
            .Build();
            
        // Assert
        message.Should().NotBeNull();
        message.To.Should().Be("1234567890");
        message.Type.Should().Be(MessageType.Template);
        message.Template.Name.Should().Be("test_template");
        message.Template.Language.Code.Should().Be("en_US");
        message.Template.Namespace.Should().Be("test_namespace");
    }
        
    [Fact]
    public void Build_WithAllComponents_ContainsAllComponents()
    {
        // Arrange & Act
        var builder = TemplateMessageBuilder.Create()
            .HeaderComponent().Done()
            .BodyComponent().Done()
            .AddButtonComponent().SubType(ComponentSubType.QuickReply).Index(0).Done()
            .AddButtonComponent().SubType(ComponentSubType.QuickReply).Index(1).Done();
            
        var message = builder.Build();
            
        // Assert
        message.Template.Components.Should().HaveCount(4);
        message.Template.Components.Should().Contain(c => c.Type == ComponentType.Header);
        message.Template.Components.Should().Contain(c => c.Type == ComponentType.Body);
        message.Template.Components.Count(c => c.Type == ComponentType.Button).Should().Be(2);
            
        // Verify button properties
        var buttons = message.Template.Components.Where(c => c.Type == ComponentType.Button).Cast<ButtonComponent>().ToList();
        buttons[0].Index.Should().Be(0);
        buttons[1].Index.Should().Be(1);
        buttons[0].SubType.Should().Be(ComponentSubType.QuickReply);
        buttons[1].SubType.Should().Be(ComponentSubType.QuickReply);
    }
}