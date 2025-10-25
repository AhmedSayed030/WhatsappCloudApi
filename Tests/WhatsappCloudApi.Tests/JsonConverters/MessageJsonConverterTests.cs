using System.Text.Json;
using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.ObjectModel;
using WhatsappCloudApi.JsonConverters;
using WhatsappCloudApi.Messages;
using WhatsappCloudApi.Messages.Objects;
using WhatsappCloudApi.Messages.Objects.MediaReference;
using WhatsappCloudApi.Messages.Types;
using Message = WhatsappCloudApi.Messages.Message;
using MessageType = WhatsappCloudApi.Messages.Types.MessageType;

namespace WhatsappCloudApi.Tests.JsonConverters;

public class MessageJsonConverterTests
{
    private JsonSerializerOptions GetJsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
    }
    

    #region Read Tests

    [Fact]
    public void Read_WithTextMessage_ReturnsTextMessageInstance()
    {
        // Arrange
        var json = @"{""type"":""text"",""text"":{""body"":""Hello world!""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<TextMessage>();
        result.Type.Should().Be(MessageType.Text);

        var textMessage = result as TextMessage;
        textMessage!.Text.Body.Should().Be("Hello world!");
    }

    [Fact]
    public void Read_WithImageMessage_ReturnsImageMessageInstance()
    {
        // Arrange
        var json = @"{""type"":""image"",""image"":{""id"":""media123""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<ImageMessage>();
        result.Type.Should().Be(MessageType.Image);

        var imageMessage = result as ImageMessage;
        imageMessage!.Image.Reference.Key.Should().Be("media123");
        imageMessage.Image.Reference.Type.Should().Be(MediaReferenceType.Id);
    }

    [Fact]
    public void Read_WithAudioMessage_ReturnsAudioMessageInstance()
    {
        // Arrange
        var json = @"{""type"":""audio"",""audio"":{""id"":""media123""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<AudioMessage>();
        result.Type.Should().Be(MessageType.Audio);

        var audioMessage = result as AudioMessage;
        audioMessage!.Audio.Reference.Key.Should().Be("media123");
        audioMessage.Audio.Reference.Type.Should().Be(MediaReferenceType.Id);
    }

    [Fact]
    public void Read_WithDocumentMessage_ReturnsDocumentMessageInstance()
    {
        // Arrange
        var json = @"{""type"":""document"",""document"":{""id"":""media123"",""filename"":""test.pdf""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<DocumentMessage>();
        result.Type.Should().Be(MessageType.Document);

        var docMessage = result as DocumentMessage;
        docMessage!.Document.Reference.Key.Should().Be("media123");
        docMessage.Document.Reference.Type.Should().Be(MediaReferenceType.Id);
        docMessage.Document.Filename.Should().Be("test.pdf");
    }

    [Fact]
    public void Read_WithVideoMessage_ReturnsVideoMessageInstance()
    {
        // Arrange
        var json = @"{""type"":""video"",""video"":{""id"":""media123"",""caption"":""My video""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<VideoMessage>();
        result.Type.Should().Be(MessageType.Video);

        var videoMessage = result as VideoMessage;
        videoMessage!.Video.Reference.Key.Should().Be("media123");
        videoMessage.Video.Reference.Type.Should().Be(MediaReferenceType.Id);
        videoMessage.Video.Caption.Should().Be("My video");
    }

    [Fact]
    public void Read_WithLocationMessage_ReturnsLocationMessageInstance()
    {
        // Arrange
        var json =
            @"{""type"":""location"",""location"":{""latitude"":40.7128,""longitude"":-74.0060,""name"":""New York City"",""address"":""New York, NY""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<LocationMessage>();
        result.Type.Should().Be(MessageType.Location);

        var locationMessage = result as LocationMessage;
        locationMessage!.Location.Latitude.Should().Be(40.7128);
        locationMessage.Location.Longitude.Should().Be(-74.0060);
        locationMessage.Location.Name.Should().Be("New York City");
        locationMessage.Location.Address.Should().Be("New York, NY");
    }

    [Fact]
    public void Read_WithReactionMessage_ReturnsReactionMessageInstance()
    {
        // Arrange
        var json = @"{""type"":""reaction"",""reaction"":{""message_id"":""wamid.12345"",""emoji"":""👍""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<Message>(json, options);
        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<ReactionMessage>();
        result.Type.Should().Be(MessageType.Reaction);

        var reactionMessage = result as ReactionMessage;
        reactionMessage!.Reaction.MessageId.Should().Be("wamid.12345");
        reactionMessage.Reaction.Emoji.Should().Be("👍");
    }

    [Fact]
    public void Read_WithStickerMessage_ReturnsStickerMessageInstance()
    {
        // Arrange
        var json = @"{""type"":""sticker"",""sticker"":{""id"":""sticker123""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<StickerMessage>();
        result.Type.Should().Be(MessageType.Sticker);

        var stickerMessage = result as StickerMessage;
        stickerMessage!.Sticker.Reference.Key.Should().Be("sticker123");
        stickerMessage.Sticker.Reference.Type.Should().Be(MediaReferenceType.Id);
    }

    [Fact]
    public void Read_WithTemplateMessage_ReturnsTemplateMessageInstance()
    {
        // Arrange
        var json = @"{""type"":""template"",""template"":{""name"":""hello_world"",""language"":{""code"":""en_US""}}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<TemplateMessage>();
        result.Type.Should().Be(MessageType.Template);

        var templateMessage = result as TemplateMessage;
        templateMessage!.Template.Name.Should().Be("hello_world");
        templateMessage.Template.Language.Code.Should().Be("en_US");
    }

    [Fact]
    public void Read_WithContactMessage_ReturnsContactMessageInstance()
    {
        // not implemented
    }

    [Fact]
    public void Read_WithInteractiveMessage_ReturnsInteractiveMessageInstance()
    {
        // not implemented
    }

    [Fact]
    public void Read_WithMissingTypeProperty_ThrowsJsonException()
    {
        // Arrange
        var json = @"{""text"":{""body"":""Hello world!""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
    
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<Message>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Missing 'type' property.");
    }
    
    [Fact]
    public void Read_WithUnsupportedMessageType_ThrowsJsonException()
    {
        // Arrange
        var json = @"{""type"":""unknown"",""unknown"":{""data"":""something""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());
    
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<Message>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Unsupported message type: unknown");
    }

    #endregion
    

    #region RoundTrip Tests
    
    
    [Fact]
    public void RoundTrip_ImageMessage_PreservesData()
    {
        // Arrange
        var originalMessage = new ImageMessage
        {
            Image = new()
            {
                Reference = new MediaReference
                {
                    Key = "media123",
                    Type = MediaReferenceType.Id
                },
                Caption = "Test image"
            }
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<Message>(originalMessage, options);
        var deserializedMessage = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        deserializedMessage.Should().BeOfType<ImageMessage>();
        var imageMessage = deserializedMessage as ImageMessage;
        imageMessage!.Image.Reference.Key.Should().Be(originalMessage.Image.Reference.Key);
        imageMessage.Image.Reference.Type.Should().Be(originalMessage.Image.Reference.Type);
        imageMessage.Image.Caption.Should().Be(originalMessage.Image.Caption);
    }
    
    [Fact]
    public void RoundTrip_AudioMessage_PreservesData()
    {
        // Arrange
        var originalMessage = new AudioMessage
        {
            Audio = new()
            {
                Reference = new MediaReference
                {
                    Key = "media123",
                    Type = MediaReferenceType.Id
                }
            }
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<Message>(originalMessage, options);
        var deserializedMessage = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        deserializedMessage.Should().BeOfType<AudioMessage>();
        var audioMessage = deserializedMessage as AudioMessage;
        audioMessage!.Audio.Reference.Key.Should().Be(originalMessage.Audio.Reference.Key);
        audioMessage.Audio.Reference.Type.Should().Be(originalMessage.Audio.Reference.Type);
    }

    [Fact]
    public void RoundTrip_LocationMessage_PreservesData()
    {
        // Arrange
        var originalMessage = new LocationMessage
        {
            Location = new()
            {
                Latitude = 40.7128,
                Longitude = -74.0060,
                Name = "New York City",
                Address = "New York, NY"
            }
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<Message>(originalMessage, options);
        var deserializedMessage = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        deserializedMessage.Should().BeOfType<LocationMessage>();
        var locationMessage = deserializedMessage as LocationMessage;
        locationMessage!.Location.Latitude.Should().Be(originalMessage.Location.Latitude);
        locationMessage.Location.Longitude.Should().Be(originalMessage.Location.Longitude);
        locationMessage.Location.Name.Should().Be(originalMessage.Location.Name);
        locationMessage.Location.Address.Should().Be(originalMessage.Location.Address);
    }

    
    [Fact]
    public void RoundTrip_ReactionMessage_PreservesData()
    {
        // Arrange
        var originalMessage = new ReactionMessage
        {
            Reaction = new()
            {
                MessageId = "wamid.12345",
                Emoji = "👍"
            }
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<Message>(originalMessage, options);
        var deserializedMessage = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        deserializedMessage.Should().BeOfType<ReactionMessage>();
        var reactionMessage = deserializedMessage as ReactionMessage;
        reactionMessage!.Reaction.MessageId.Should().Be(originalMessage.Reaction.MessageId);
        reactionMessage.Reaction.Emoji.Should().Be(originalMessage.Reaction.Emoji);
    }
    
    [Fact]
    public void RoundTrip_StickerMessage_PreservesData()
    {
        // Arrange
        var originalMessage = new StickerMessage
        {
            Sticker = new()
            {
                Reference = new MediaReference
                {
                    Key = "sticker123",
                    Type = MediaReferenceType.Id
                }
            }
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<Message>(originalMessage, options);
        var deserializedMessage = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        deserializedMessage.Should().BeOfType<StickerMessage>();
        var stickerMessage = deserializedMessage as StickerMessage;
        stickerMessage!.Sticker.Reference.Key.Should().Be(originalMessage.Sticker.Reference.Key);
        stickerMessage.Sticker.Reference.Type.Should().Be(originalMessage.Sticker.Reference.Type);
    }
    
    [Fact]
    public void RoundTrip_TemplateMessage_PreservesData()
    {
        // Arrange
        var originalMessage = new TemplateMessage
        {
            Template = new()
            {
                Name = "hello_world",
                Language = new LanguageObject
                {
                    Code = "en_US"
                }
            }
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<Message>(originalMessage, options);
        var deserializedMessage = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        deserializedMessage.Should().BeOfType<TemplateMessage>();
        var templateMessage = deserializedMessage as TemplateMessage;
        templateMessage!.Template.Name.Should().Be(originalMessage.Template.Name);
        templateMessage.Template.Language.Code.Should().Be(originalMessage.Template.Language.Code);
    }
    
    [Fact]
    public void RoundTrip_VideoMessage_PreservesData()
    {
        // Arrange
        var originalMessage = new VideoMessage
        {
            Video = new()
            {
                Reference = new MediaReference
                {
                    Key = "media123",
                    Type = MediaReferenceType.Id
                },
                Caption = "My video"
            }
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<Message>(originalMessage, options);
        var deserializedMessage = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        deserializedMessage.Should().BeOfType<VideoMessage>();
        var videoMessage = deserializedMessage as VideoMessage;
        videoMessage!.Video.Reference.Key.Should().Be(originalMessage.Video.Reference.Key);
        videoMessage.Video.Reference.Type.Should().Be(originalMessage.Video.Reference.Type);
        videoMessage.Video.Caption.Should().Be(originalMessage.Video.Caption);
    }
    
    [Fact]
    public void RoundTrip_DocumentMessage_PreservesData()
    {
        // Arrange
        var originalMessage = new DocumentMessage
        {
            Document = new()
            {
                Reference = new MediaReference
                {
                    Key = "media123",
                    Type = MediaReferenceType.Id
                },
                Filename = "test.pdf"
            }
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<Message>(originalMessage, options);
        var deserializedMessage = JsonSerializer.Deserialize<Message>(json, options);

        // Assert
        deserializedMessage.Should().BeOfType<DocumentMessage>();
        var documentMessage = deserializedMessage as DocumentMessage;
        documentMessage!.Document.Reference.Key.Should().Be(originalMessage.Document.Reference.Key);
        documentMessage.Document.Reference.Type.Should().Be(originalMessage.Document.Reference.Type);
        documentMessage.Document.Filename.Should().Be(originalMessage.Document.Filename);
    }
    
    #endregion
}