using System.Text.Json;
using FluentAssertions;
using FluentAssertions.Json;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Newtonsoft.Json.Linq;
using WhatsappCloudApi.Messages;
using WhatsappCloudApi.Messages.Objects;
using WhatsappCloudApi.Messages.Objects.Components;
using WhatsappCloudApi.Messages.Objects.MediaReference;
using WhatsappCloudApi.Messages.Objects.Parameters;
using WhatsappCloudApi.Messages.Types;
using Message = WhatsappCloudApi.Messages.Message;

namespace WhatsappCloudApi.Tests.Messages;
public class MessageSerializationTests
{
    [Fact]
    public void TextMessage_Should_Match_API_Json()
    {
        // Arrange
        var expectedJson = @"{
          ""messaging_product"": ""whatsapp"",
          ""recipient_type"": ""individual"",
          ""to"": ""201000000000"",
          ""type"": ""text"",
          ""text"": {""preview_url"": false, ""body"": ""Hello world!"" }
        }";
        var msg = new TextMessage
        {
            To = "201000000000",
            Text = new TextObject { Body = "Hello world!" }
        };
        
        // Act
        var actualJson = JsonSerializer.Serialize<Message>(msg);
        
        // Assert
        JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    }

    [Fact]
    public void ImageMessage_Should_Match_API_Json()
    {
        // Arrange
        var expectedJson = @"{
          ""messaging_product"": ""whatsapp"",
          ""recipient_type"": ""individual"",
          ""to"": ""201000000000"",
          ""type"": ""image"",
          ""image"": { ""link"": ""https://img.com/pic.jpg"" }
        }";
        var msg = new ImageMessage
        {
            To = "201000000000",
            Image = new ImageObject
            {
                Reference = new MediaReference
                {
                    Type = MediaReferenceType.Link,
                    Key = "https://img.com/pic.jpg",
                }
            }
        };
        
        
        // Act
        var actualJson = JsonSerializer.Serialize<Message>(msg);
        
        // Assert
        JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    }

    [Fact]
    public void AudioMessage_Should_Match_API_Json()
    {
        // Arrange
        var expectedJson = @"{
          ""messaging_product"": ""whatsapp"",
          ""recipient_type"": ""individual"",
          ""to"": ""201234567890"",
          ""type"": ""audio"",
          ""audio"": { ""link"": ""https://example.com/audio.mp3"" }
        }";
        
        var msg = new AudioMessage
        {
            To = "201234567890",
            Audio = new AudioObject
            {
                Reference = new MediaReference
                {
                    Type = MediaReferenceType.Link,
                    Key = "https://example.com/audio.mp3"
                }
            }
        };
        
        
        // Act
        var actualJson = JsonSerializer.Serialize<Message>(msg);
        
        // Assert
        JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    }

    [Fact]
    public void VideoMessage_Should_Match_API_Json()
    {
        // Arrange
        var expectedJson = @"{
          ""messaging_product"": ""whatsapp"",
          ""recipient_type"": ""individual"",
          ""to"": ""201234567890"",
          ""type"": ""video"",
          ""video"": { 
            ""link"": ""https://example.com/video.mp4"",
            ""caption"": ""Check out this video""
          }
        }";
        
        var msg = new VideoMessage
        {
            To = "201234567890",
            Video = new VideoObject
            {
                Caption = "Check out this video",
                Reference = new MediaReference
                {
                    Type = MediaReferenceType.Link,
                    Key = "https://example.com/video.mp4",
                },
            }
        };
        
        // Act
        var actualJson = JsonSerializer.Serialize<Message>(msg);
        
        // Assert
        JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    }

    [Fact]
    public void DocumentMessage_Should_Match_API_Json()
    {
        // Arrange
        var expectedJson = @"{
          ""messaging_product"": ""whatsapp"",
          ""recipient_type"": ""individual"",
          ""to"": ""201234567890"",
          ""type"": ""document"",
          ""document"": {
            ""link"": ""https://example.com/document.pdf"",
            ""caption"": ""Important document"",
            ""filename"": ""report.pdf""
          }
        }";
        
        var msg = new DocumentMessage
        {
            To = "201234567890",
            Document = new DocumentObject
            {
                Reference = new MediaReference
                {
                    Type = MediaReferenceType.Link,
                    Key = "https://example.com/document.pdf"
                },
                Caption = "Important document",
                Filename = "report.pdf"
            }
        };
        
        // Act
        var actualJson = JsonSerializer.Serialize<Message>(msg);
        
        // Assert
        JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    }

    [Fact]
    public void LocationMessage_Should_Match_API_Json()
    {
        // Arrange
        var expectedJson = @"{
          ""messaging_product"": ""whatsapp"",
          ""recipient_type"": ""individual"",
          ""to"": ""201234567890"",
          ""type"": ""location"",
          ""location"": {
            ""latitude"": 30.0444,
            ""longitude"": 31.2357,
            ""name"": ""Cairo Tower"",
            ""address"": ""Zamalek, Cairo, Egypt""
          }
        }";
        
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
        var actualJson = JsonSerializer.Serialize<Message>(msg);
        
        // Assert
        JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    }

    [Fact]
    public void StickerMessage_Should_Match_API_Json()
    {
        // Arrange
        var expectedJson = @"{
          ""messaging_product"": ""whatsapp"",
          ""recipient_type"": ""individual"",
          ""to"": ""201000000000"",
          ""type"": ""sticker"",
          ""sticker"": { ""id"": ""sticker1"" }
        }";
        var msg = new StickerMessage
        {
            To = "201000000000",
            Sticker = new StickerObject
            {
                Reference = new MediaReference
                {
                    Type = MediaReferenceType.Id,
                    Key = "sticker1"
                }
            }
        };
        
        // Act
        var actualJson = JsonSerializer.Serialize<Message>(msg);
        
        // Assert
        JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    }

    [Fact]
    public void TemplateMessage_Should_Match_API_Json_With_All_Fields()
    {
        // Arrange
        var expectedJson = @"{
          ""messaging_product"": ""whatsapp"",
          ""recipient_type"": ""individual"",
          ""to"": ""201234567890"",
          ""type"": ""template"",
          ""template"": {
            ""name"": ""order_confirmation"",
            ""language"": { ""code"": ""en_US"" },
            ""namespace"": ""namespace_id"",
            ""components"": [
              {
                ""type"": ""header"",
                ""parameters"": [
                  { ""type"": ""image"", ""image"": { ""link"": ""https://img.com/header.jpg"" } }
                ]
              },
              {
                ""type"": ""body"",
                ""parameters"": [
                  { ""type"": ""text"", ""text"": ""Ahmed"" },
                  { ""type"": ""currency"", ""currency"": { ""fallback_value"": ""$100"", ""code"": ""USD"", ""amount_1000"": 100000 } },
                  { ""type"": ""date_time"", ""date_time"": { ""fallback_value"": ""2025-01-01T12:00:00Z"" } }
                ]
              },
              {
                ""type"": ""button"",
                ""sub_type"": ""quick_reply"",
                ""index"": 0,
                ""parameters"": [
                  { ""type"": ""payload"", ""payload"": ""PAYLOAD_VALUE"" }
                ]
              },
              {
                ""type"": ""button"",
                ""sub_type"": ""url"",
                ""index"": 1,
                ""parameters"": [
                  { ""type"": ""text"", ""text"": ""track"" }
                ]
              }
            ]
          }
        }";

        var msg = new TemplateMessage
        {
            To = "201234567890",
            Template = new TemplateMessageObject
            {
                Name = "order_confirmation",
                Language = new LanguageObject() { Code = "en_US" },
                Namespace = "namespace_id",
                Components =
                [
                    new HeaderComponent
                    {
                        Parameters =
                        [
                            new ImageParameter
                            {
                                Image = new ImageObject
                                {
                                    Reference = new MediaReference
                                    {
                                        Key = "https://img.com/header.jpg",
                                        Type = MediaReferenceType.Link
                                    }
                                }
                            }
                        ]
                    },
                    new BodyComponent
                    {
                        Parameters =
                        [
                            new TextParameter { Text = "Ahmed" },
                            new CurrencyParameter
                            {
                                Currency = new CurrencyObject
                                {
                                    FallbackValue = "$100",
                                    Code = "USD",
                                    Amount = 100000
                                }
                            },
                            new DateTimeParameter
                            {
                                DateTime = new DateTimeObject
                                {
                                    DateTime = "2025-01-01T12:00:00Z"
                                }
                            }
                        ]
                    },
                    new ButtonComponent
                    {
                        SubType = ComponentSubType.QuickReply,
                        Index = 0,
                        Parameters =
                        [
                            new ButtonParameter
                            {
                                Type = ButtonParameterType.Payload,
                                Payload = "PAYLOAD_VALUE"
                            }
                        ]
                    },
                    new ButtonComponent
                    {
                        SubType = ComponentSubType.Url,
                        Index = 1,
                        Parameters =
                        [
                            new ButtonParameter
                            {
                                Type = ButtonParameterType.Text,
                                Text = "track"
                            }
                        ]
                    }
                ]
            }
        };
        
        // Act
        var actualJson = JsonSerializer.Serialize<Message>(msg);
        
        // Assert
        JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    }
    
    [Fact]
    public void ReactionMessage_Should_Match_API_Json()
    {
        // Arrange
        var expectedJson = @"{
          ""messaging_product"": ""whatsapp"",
          ""recipient_type"": ""individual"",
          ""to"": ""201234567890"",
          ""type"": ""reaction"",
          ""reaction"": {
            ""message_id"": ""orig-msg-id"",
            ""emoji"": ""👍""
          }
        }";
        var msg = new ReactionMessage
        {
            To = "201234567890",
            Reaction = new ReactionObject
            {
                MessageId = "orig-msg-id",
                Emoji = "👍"
            }
        };
        
        // Act
        var actualJson = JsonSerializer.Serialize<Message>(msg);
        
        // Assert
        JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    }
    
    [Fact]
public void Context_Should_Use_Correct_JsonPropertyName()
{
    // Arrange
    var messageId = "test-message-id-123";
    var expectedJson = @"{
      ""messaging_product"": ""whatsapp"",
      ""recipient_type"": ""individual"",
      ""to"": ""201234567890"",
      ""type"": ""text"",
      ""text"": {""preview_url"": false, ""body"": ""Test message"" },
      ""context"": {""message_id"": ""test-message-id-123"" }
    }";
    
    var msg = new TextMessage
    {
        To = "201234567890",
        Text = new TextObject { Body = "Test message" },
        Context = new ContextObject { MessageId = messageId }
    };
    
    // Act
    var actualJson = JsonSerializer.Serialize<Message>(msg);
    
    // Assert
    JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    JToken.Parse(actualJson)["context"]!["message_id"]!.Value<string>().Should().Be(messageId);
}

[Fact]
public void BizOpaqueCallbackData_Should_Use_Correct_JsonPropertyName()
{
    // Arrange
    var callbackData = "custom-callback-data-123";
    var expectedJson = @"{
      ""messaging_product"": ""whatsapp"",
      ""recipient_type"": ""individual"",
      ""to"": ""201234567890"",
      ""type"": ""text"",
      ""text"": {""preview_url"": false, ""body"": ""Test message"" },
      ""biz_opaque_callback_data"": ""custom-callback-data-123""
    }";
    
    var msg = new TextMessage
    {
        To = "201234567890",
        Text = new TextObject { Body = "Test message" },
        BizOpaqueCallbackData = callbackData
    };
    
    // Act
    var actualJson = JsonSerializer.Serialize<Message>(msg);
    
    // Assert
    JToken.Parse(actualJson).Should().BeEquivalentTo(JToken.Parse(expectedJson));
    JToken.Parse(actualJson)["biz_opaque_callback_data"]!.Value<string>().Should().Be(callbackData);
}
}