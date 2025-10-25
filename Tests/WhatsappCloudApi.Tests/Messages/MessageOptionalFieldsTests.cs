using System.Text.Json;
using FluentAssertions;
using FluentAssertions.Json;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Newtonsoft.Json.Linq;
using WhatsappCloudApi.Messages;
using WhatsappCloudApi.Messages.Objects;
using WhatsappCloudApi.Messages.Objects.MediaReference;
using WhatsappCloudApi.Messages.Objects.Parameters;
using WhatsappCloudApi.Messages.Types;
using Message = WhatsappCloudApi.Messages.Message;

#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace WhatsappCloudApi.Tests.Messages;

public class MessageOptionalFieldsTests
{
    #region Common Message Optional Fields Tests
    
    [Fact]
    public void Should_Not_Serialize_Null_Context_And_BizOpaqueCallbackData()
    {
        // Arrange
        var msg = new TextMessage
        {
            To = "201234567890",
            Text = new TextObject { Body = "Test" },
            Context = null,
            BizOpaqueCallbackData = null
        };

        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["context"].Should().BeNull();
        parsed["biz_opaque_callback_data"].Should().BeNull();
    }

    [Fact]
    public void Should_Serialize_Context_And_BizOpaqueCallbackData_When_Not_Null()
    {
        // Arrange
        var msg = new TextMessage
        {
            To = "201234567890",
            Text = new TextObject { Body = "Test" },
            Context = new ContextObject { MessageId = "msg123" },
            BizOpaqueCallbackData = "custom-data"
        };

        // Act
        var json = JsonSerializer.Serialize<Message>(msg);

        // Assert
        var expectedJson = @"{
          ""messaging_product"": ""whatsapp"",
          ""recipient_type"": ""individual"",
          ""to"": ""201234567890"",
          ""type"": ""text"",
          ""text"": {""preview_url"": false, ""body"": ""Test"" },
          ""context"": {""message_id"": ""msg123"" },
          ""biz_opaque_callback_data"": ""custom-data""
        }";

        JToken.Parse(json).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    }

    [Fact]
    public void Should_Serialize_Only_BizOpaqueCallbackData_When_Context_Is_Null()
    {
        // Arrange
        var msg = new TextMessage
        {
            To = "201234567890",
            Text = new TextObject { Body = "Test" },
            Context = null,
            BizOpaqueCallbackData = "custom-data"
        };

        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);

        // Assert
        parsed["context"].Should().BeNull();
        parsed["biz_opaque_callback_data"].Should().NotBeNull();
        parsed["biz_opaque_callback_data"]!.Value<string>().Should().Be("custom-data");
    }

    [Fact]
    public void Should_Serialize_Only_Context_When_BizOpaqueCallbackData_Is_Null()
    {
        // Arrange
        var msg = new TextMessage
        {
            To = "201234567890",
            Text = new TextObject { Body = "Test" },
            Context = new ContextObject { MessageId = "msg123" },
            BizOpaqueCallbackData = null
        };

        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);

        // Assert
        parsed["context"].Should().NotBeNull();
        parsed["context"]!["message_id"]!.Value<string>().Should().Be("msg123");
        parsed["biz_opaque_callback_data"].Should().BeNull();
    }
    
    #endregion

    #region Media Objects Optional Fields Tests
    
    [Fact]
    public void Should_Not_Serialize_Null_Caption_In_MediaObjects()
    {
        // Arrange
        var msg = new ImageMessage
        {
            To = "201234567890",
            Image = new ImageObject
            {
                Reference = new MediaReference
                {
                    Type = MediaReferenceType.Link,
                    Key = "https://example.com/image.jpg"
                },
                Caption = null
            }
        };
        
        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["image"]["caption"].Should().BeNull();
    }
    
    [Fact]
    public void Should_Serialize_Caption_When_Not_Null_In_MediaObjects()
    {
        // Arrange
        var msg = new ImageMessage
        {
            To = "201234567890",
            Image = new ImageObject
            {
                Reference = new MediaReference
                {
                    Type = MediaReferenceType.Link,
                    Key = "https://example.com/image.jpg"
                },
                Caption = "Test Caption"
            }
        };
        
        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["image"]["caption"].Should().NotBeNull();
        parsed["image"]["caption"]!.Value<string>().Should().Be("Test Caption");
    }
    
    [Fact]
    public void Should_Not_Serialize_Null_Filename_In_DocumentObject()
    {
        // Arrange
        var msg = new DocumentMessage
        {
            To = "201234567890"
        };
        msg.Document.Reference.Type = MediaReferenceType.Link;
        msg.Document.Reference.Key = "https://example.com/doc.pdf";
        msg.Document.Filename = null;
        
        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["document"]["filename"].Should().BeNull();
    }
    
    [Fact]
    public void Should_Serialize_Filename_When_Not_Null_In_DocumentObject()
    {
        // Arrange
        var msg = new DocumentMessage
        {
            To = "201234567890",
            Document = new DocumentObject
            {
                Reference = new MediaReference
                {
                    Type = MediaReferenceType.Link,
                    Key = "https://example.com/doc.pdf"
                },
                Filename = "test-document.pdf"
            }
            
        };
        
        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["document"]["filename"].Should().NotBeNull();
        parsed["document"]["filename"]!.Value<string>().Should().Be("test-document.pdf");
    }
    
    #endregion
    
    #region Location Object Optional Fields Tests
    
    [Fact]
    public void Should_Not_Serialize_Null_Name_And_Address_In_LocationObject()
    {
        // Arrange
        var msg = new LocationMessage
        {
            To = "201234567890",
            Location = {
                Latitude = 30.0444,
                Longitude = 31.2357,
                Name = null,
                Address = null
            }
        };
        
        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["location"]["name"].Should().BeNull();
        parsed["location"]["address"].Should().BeNull();
    }
    
    [Fact]
    public void Should_Serialize_Name_And_Address_When_Not_Null_In_LocationObject()
    {
        // Arrange
        var msg = new LocationMessage
        {
            To = "201234567890",
            Location = {
                Latitude = 30.0444,
                Longitude = 31.2357,
                Name = "Cairo Tower",
                Address = "Zamalek, Cairo, Egypt"
            }
        };
        
        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["location"]["name"].Should().NotBeNull();
        parsed["location"]["name"]!.Value<string>().Should().Be("Cairo Tower");
        parsed["location"]["address"].Should().NotBeNull();
        parsed["location"]["address"]!.Value<string>().Should().Be("Zamalek, Cairo, Egypt");
    }
    
    [Fact]
    public void Should_Serialize_Only_Name_When_Address_Is_Null_In_LocationObject()
    {
        // Arrange
        var msg = new LocationMessage
        {
            To = "201234567890",
            Location = {
                Latitude = 30.0444,
                Longitude = 31.2357,
                Name = "Cairo Tower",
                Address = null
            }
        };
        
        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["location"]["name"].Should().NotBeNull();
        parsed["location"]["name"]!.Value<string>().Should().Be("Cairo Tower");
        parsed["location"]["address"].Should().BeNull();
    }
    
    [Fact]
    public void Should_Serialize_Only_Address_When_Name_Is_Null_In_LocationObject()
    {
        // Arrange
        var msg = new LocationMessage
        {
            To = "201234567890",
            Location = {
                Latitude = 30.0444,
                Longitude = 31.2357,
                Name = null,
                Address = "Zamalek, Cairo, Egypt"
            }
        };
        
        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["location"]["name"].Should().BeNull();
        parsed["location"]["address"].Should().NotBeNull();
        parsed["location"]["address"]!.Value<string>().Should().Be("Zamalek, Cairo, Egypt");
    }
    
    #endregion

    #region Template Message Optional Fields Tests
    
    [Fact]
    public void Should_Not_Serialize_Null_Namespace_In_TemplateMessageObject()
    {
        // Arrange
        var msg = new TemplateMessage
        {
            To = "201234567890",
            Template = new TemplateMessageObject
            {
                Name = "sample_template",
                Language = new LanguageObject() { Code = "en_US" },
                Namespace = null
            }
        };
        
        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["template"]["namespace"].Should().BeNull();
    }
    
    [Fact]
    public void Should_Serialize_Namespace_When_Not_Null_In_TemplateMessageObject()
    {
        // Arrange
        var msg = new TemplateMessage
        {
            To = "201234567890",
            Template = new TemplateMessageObject
            {
                Name = "sample_template",
                Language = new LanguageObject() { Code = "en_US" },
                Namespace = "custom_namespace"
            }
        };
        
        // Act
        var json = JsonSerializer.Serialize<Message>(msg);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["template"]["namespace"].Should().NotBeNull();
        parsed["template"]["namespace"]!.Value<string>().Should().Be("custom_namespace");
    }
    
    #endregion
    
    #region Button Parameter Optional Fields Tests
    
    [Fact]
    public void Should_Not_Serialize_Null_Payload_And_Text_In_ButtonParameter()
    {
        // Arrange
        var buttonParam = new ButtonParameter
        {
            Type = ButtonParameterType.Payload,
            Payload = null,
            Text = null
        };
        
        // Act
        var json = JsonSerializer.Serialize(buttonParam);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["payload"].Should().BeNull();
        parsed["text"].Should().BeNull();
    }
    
    [Fact]
    public void Should_Serialize_Only_Payload_When_Text_Is_Null_In_ButtonParameter()
    {
        // Arrange
        var buttonParam = new ButtonParameter
        {
            Type = ButtonParameterType.Payload,
            Payload = "test_payload",
            Text = null
        };
        
        // Act
        var json = JsonSerializer.Serialize(buttonParam);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["payload"].Should().NotBeNull();
        parsed["payload"]!.Value<string>().Should().Be("test_payload");
        parsed["text"].Should().BeNull();
    }
    
    [Fact]
    public void Should_Serialize_Only_Text_When_Payload_Is_Null_In_ButtonParameter()
    {
        // Arrange
        var buttonParam = new ButtonParameter
        {
            Type = ButtonParameterType.Text,
            Payload = null,
            Text = "button_text"
        };
        
        // Act
        var json = JsonSerializer.Serialize(buttonParam);
        var parsed = JToken.Parse(json);
        
        // Assert
        parsed["payload"].Should().BeNull();
        parsed["text"].Should().NotBeNull();
        parsed["text"]!.Value<string>().Should().Be("button_text");
    }
    
    #endregion
}