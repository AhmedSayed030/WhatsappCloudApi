using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.ObjectModel;
using WhatsappCloudApi.Builders.Message;
using WhatsappCloudApi.Messages;
using WhatsappCloudApi.Messages.Types;
using Message = WhatsappCloudApi.Messages.Message;
using MessageType = WhatsappCloudApi.Messages.Types.MessageType;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace WhatsappCloudApi.Tests.Builders;

public class MessageBuilderBaseTests
{
    private class TestMessageBuilder : MessageBuilderBase<TestMessageBuilder, TestMessage>
    {
        public static TestMessageBuilder Create() => new();
    }
        
    private class TestMessage : Message
    {
        public TestMessage() : base(MessageType.Text) { }
    }
        
    [Fact]
    public void To_SetsRecipientPhoneNumber()
    {
        // Arrange
        var builder = TestMessageBuilder.Create();
        var phone = "1234567890";
            
        // Act
        var result = builder.To(phone);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().To.Should().Be(phone);
    }
        
    [Fact]
    public void ReplyingTo_SetsMessageContext()
    {
        // Arrange
        var builder = TestMessageBuilder.Create();
        var messageId = "message123";
            
        // Act
        var result = builder.ReplyingTo(messageId);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Context.Should().NotBeNull();
        builder.Build().Context.MessageId.Should().Be(messageId);
    }
        
    [Fact]
    public void BizOpaqueCallbackData_SetsCallbackData()
    {
        // Arrange
        var builder = TestMessageBuilder.Create();
        var callbackData = "callback123";
            
        // Act
        var result = builder.BizOpaqueCallbackData(callbackData);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().BizOpaqueCallbackData.Should().Be(callbackData);
    }
        
    [Fact]
    public void Build_ReturnsConfiguredMessage()
    {
        // Arrange
        var builder = TestMessageBuilder.Create()
            .To("1234567890")
            .ReplyingTo("message123")
            .BizOpaqueCallbackData("callback123");
            
        // Act
        var message = builder.Build();
            
        // Assert
        message.Should().NotBeNull();
        message.To.Should().Be("1234567890");
        message.Context.MessageId.Should().Be("message123");
        message.BizOpaqueCallbackData.Should().Be("callback123");
        message.Type.Should().Be(MessageType.Text);
    }
        
    [Fact]
    public void Build_MultipleCalls_ReturnsSameInstance()
    {
        // Arrange
        var builder = TestMessageBuilder.Create();
            
        // Act
        var message1 = builder.Build();
        var message2 = builder.Build();
            
        // Assert
        message1.Should().BeSameAs(message2);
    }
}