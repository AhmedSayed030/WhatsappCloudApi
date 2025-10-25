using System.Text.Json;
using FluentAssertions;
using WhatsappCloudApi.JsonConverters;
using WhatsappCloudApi.Messages.Objects;
using WhatsappCloudApi.Messages.Objects.MediaReference;
using WhatsappCloudApi.Messages.Objects.Parameters;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;
using WhatsappCloudApi.Messages.Types;

namespace WhatsappCloudApi.Tests.JsonConverters;

public class ParameterConvertersTests
{
    private JsonSerializerOptions GetJsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
    }

    #region BodyParameterConverter Tests

    [Fact]
    public void BodyParameter_Read_WithTextParameter_ReturnsTextParameterInstance()
    {
        // Arrange
        var json = @"{""type"":""text"",""text"":""Hello world""}";
        var options = GetJsonOptions();
        options.Converters.Add(new BodyParameterConverter());

        // Act
        var result = JsonSerializer.Deserialize<IBodyParameter>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<TextParameter>();
        var textParam = result as TextParameter;
        textParam!.Type.Should().Be(ParameterType.Text);
        textParam.Text.Should().Be("Hello world");
    }

    [Fact]
    public void BodyParameter_Read_WithCurrencyParameter_ReturnsCurrencyParameterInstance()
    {
        // Arrange
        var json = @"{""type"":""currency"",""currency"":{""code"":""USD"",""amount_1000"":1000,""fallback_value"":""$10.00""}}";
        var options = GetJsonOptions(); 
        options.Converters.Add(new BodyParameterConverter());

        // Act
        var result = JsonSerializer.Deserialize<IBodyParameter>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<CurrencyParameter>();
        var currencyParam = result as CurrencyParameter;
        currencyParam!.Type.Should().Be(ParameterType.Currency);
        currencyParam.Currency.Code.Should().Be("USD");
        currencyParam.Currency.Amount.Should().Be(1000M);
        currencyParam.Currency.FallbackValue.Should().Be("$10.00");
    }

    [Fact]
    public void BodyParameter_Read_WithDateTimeParameter_ReturnsDateTimeParameterInstance()
    {
        // Arrange
        var json = @"{""type"":""date_time"",""date_time"":{""fallback_value"":""January 1, 2023""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new BodyParameterConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<IBodyParameter>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<DateTimeParameter>();
        var dateTimeParam = result as DateTimeParameter;
        dateTimeParam!.Type.Should().Be(ParameterType.DateTime);
        dateTimeParam.DateTime.DateTime.Should().Be("January 1, 2023");
    }

    [Fact]
    public void BodyParameter_Read_WithMissingTypeProperty_ThrowsJsonException()
    {
        // Arrange
        var json = @"{""text"":""Hello world""}";
        var options = GetJsonOptions();
        options.Converters.Add(new BodyParameterConverter());
        
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<IBodyParameter>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Missing 'type' property");
    }

    [Fact]
    public void BodyParameter_Read_WithUnknownType_ThrowsJsonException()
    {
        // Arrange
        var json = @"{""type"":""unknown"",""value"":""test""}";
        var options = GetJsonOptions();
        options.Converters.Add(new BodyParameterConverter());
        
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<IBodyParameter>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Unknown parameter type: unknown");
    }
    
    [Fact]
    public void BodyParameter_Read_NotStartObject_ThrowsJsonException()
    {
        // Arrange
        var json = @"""invalid""";
        var options = GetJsonOptions();
        options.Converters.Add(new BodyParameterConverter());
        
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<IBodyParameter>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Expected StartObject token");
    }
    

    #endregion

    #region ButtonParameterConverter Tests

    [Fact]
    public void ButtonParameter_Read_DeserializesButtonParameter()
    {
        // Arrange
        var json = @"{""type"":""payload"",""payload"":""CONFIRM_ORDER""}";
        var options = GetJsonOptions();
        options.Converters.Add(new ButtonParameterConverter());

        // Act
        var result = JsonSerializer.Deserialize<IButtonParameter>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<ButtonParameter>();
        var buttonParam = result as ButtonParameter;
        buttonParam!.Type.Should().Be(ButtonParameterType.Payload);
        buttonParam.Payload.Should().Be("CONFIRM_ORDER");
    }
    
    [Fact]
    public void ButtonParameter_Read_NotStartObject_ThrowsJsonException()
    {
        // Arrange
        var json = @"""invalid""";
        var options = GetJsonOptions();
        options.Converters.Add(new ButtonParameterConverter());
        
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<IBodyParameter>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Expected StartObject token");
    }
    

    #endregion

    #region HeaderParameterConverter Tests

    [Fact]
    public void HeaderParameter_Read_WithTextParameter_ReturnsTextParameterInstance()
    {
        // Arrange
        var json = @"{""type"":""text"",""text"":""Welcome Message""}";
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());

        // Act
        var result = JsonSerializer.Deserialize<IHeaderParameter>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<TextParameter>();
        var textParam = result as TextParameter;
        textParam!.Type.Should().Be(ParameterType.Text);
        textParam.Text.Should().Be("Welcome Message");
    }

    [Fact]
    public void HeaderParameter_Read_WithImageParameter_ReturnsImageParameterInstance()
    {
        // Arrange
        var json = @"{""type"":""image"",""image"":{""link"":""https://example.com/image.jpg""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<IHeaderParameter>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<ImageParameter>();

        var imageParam = result as ImageParameter;
        imageParam!.Type.Should().Be(ParameterType.Image);
        imageParam.Image.Reference.Type.Should().Be(MediaReferenceType.Link);
        imageParam.Image.Reference.Key.Should().Be("https://example.com/image.jpg");
    }


    [Fact]
    public void HeaderParameter_Read_WithDocumentParameter_ReturnsDocumentParameterInstance()
    {
        // Arrange
        var json = @"{""type"":""document"",""document"":{""link"":""https://example.com/doc.pdf"",""filename"":""test.pdf""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());
    
        
        var result = JsonSerializer.Deserialize<IHeaderParameter>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<DocumentParameter>();
        var docParam = result as DocumentParameter;
        docParam!.Type.Should().Be(ParameterType.Document);
        docParam.Document.Reference.Type.Should().Be(MediaReferenceType.Link);
        docParam.Document.Reference.Key.Should().Be("https://example.com/doc.pdf");
        docParam.Document.Filename.Should().Be("test.pdf");
    }
    
    [Fact]
    public void HeaderParameter_Read_WithVideoParameter_ReturnsVideoParameterInstance()
    {
        // Arrange
        var json = @"{""type"":""video"",""video"":{""link"":""https://example.com/video.mp4""}}";
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());

        // Act
        var result = JsonSerializer.Deserialize<IHeaderParameter>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<VideoParameter>();
        var videoParam = result as VideoParameter;
        videoParam!.Type.Should().Be(ParameterType.Video);
        videoParam.Video.Reference.Type.Should().Be(MediaReferenceType.Link);
        videoParam.Video.Reference.Key.Should().Be("https://example.com/video.mp4");
    }

    [Fact]
    public void HeaderParameter_Read_NotStartObject_ThrowsJsonException()
    {
        // Arrange
        var json = @"""invalid""";
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());
        
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<IHeaderParameter>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Expected StartObject token");
    }

    [Fact]
    public void HeaderParameter_Read_WithMissingTypeProperty_ThrowsJsonException()
    {
        // Arrange
        var json = @"{""text"":""Welcome message""}";
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());
        
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<IHeaderParameter>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Missing 'type' property");
    }

    [Fact]
    public void HeaderParameter_Read_WithUnknownType_ThrowsJsonException()
    {
        // Arrange
        var json = @"{""type"":""unknown"",""value"":""test""}";
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());
        
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<IHeaderParameter>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Unknown parameter type: unknown");
    }

    #endregion

    #region RoundTrip Tests
    
    [Fact]
    public void RoundTrip_BodyParameter_TextParameter_PreservesData()
    {
        // Arrange
        var originalParam = new TextParameter { Text = "Hello world" };
        
        var options = GetJsonOptions();
        options.Converters.Add(new BodyParameterConverter());
        
        // Act
        var json = JsonSerializer.Serialize<IBodyParameter>(originalParam, options);
        var deserializedParam = JsonSerializer.Deserialize<IBodyParameter>(json, options);
        
        // Assert
        deserializedParam.Should().BeOfType<TextParameter>();
        var textParam = deserializedParam as TextParameter;
        textParam!.Text.Should().Be(originalParam.Text);
    }
    
    [Fact]
    public void RoundTrip_BodyParameter_CurrencyParameter_PreservesData()
    {
        // Arrange
        var originalParam = new CurrencyParameter
        {
            Currency = new CurrencyObject
            {
                Code = "USD",
                Amount = 1000M,
                FallbackValue = "$10.00"
            }
        };
        
        var options = GetJsonOptions();
        options.Converters.Add(new BodyParameterConverter());
        
        // Act
        var json = JsonSerializer.Serialize<IBodyParameter>(originalParam, options);
        var deserializedParam = JsonSerializer.Deserialize<IBodyParameter>(json, options);
        
        // Assert
        deserializedParam.Should().BeOfType<CurrencyParameter>();
        var currencyParam = deserializedParam as CurrencyParameter;
        currencyParam!.Currency.Code.Should().Be(originalParam.Currency.Code);
        currencyParam.Currency.Amount.Should().Be(originalParam.Currency.Amount);
        currencyParam.Currency.FallbackValue.Should().Be(originalParam.Currency.FallbackValue);
    }
    
    [Fact]
    public void RoundTrip_BodyParameter_DateTimeParameter_PreservesData()
    {
        // Arrange
        var originalParam = new DateTimeParameter
        {
            DateTime = new DateTimeObject
            {
                DateTime = "January 1, 2023"
            }
        };
        
        var options = GetJsonOptions();
        options.Converters.Add(new BodyParameterConverter());
        
        // Act
        var json = JsonSerializer.Serialize<IBodyParameter>(originalParam, options);
        var deserializedParam = JsonSerializer.Deserialize<IBodyParameter>(json, options);
        
        // Assert
        deserializedParam.Should().BeOfType<DateTimeParameter>();
        var dateTimeParam = deserializedParam as DateTimeParameter;
        dateTimeParam!.DateTime.DateTime.Should().Be(originalParam.DateTime.DateTime);
    }
    
    [Fact]
    public void RoundTrip_ButtonParameter_PayloadParameter_PreservesData()
    {
        // Arrange
        var originalParam = new ButtonParameter
        {
            Type = ButtonParameterType.Payload,
            Payload = "CONFIRM_ORDER"
        };
        
        var options = GetJsonOptions();
        options.Converters.Add(new ButtonParameterConverter());
        
        // Act
        var json = JsonSerializer.Serialize<IButtonParameter>(originalParam, options);
        var deserializedParam = JsonSerializer.Deserialize<IButtonParameter>(json, options);
        
        // Assert
        deserializedParam.Should().BeOfType<ButtonParameter>();
        var buttonParam = deserializedParam as ButtonParameter;
        buttonParam!.Payload.Should().Be(originalParam.Payload);
    }
    

    [Fact]
    public void RoundTrip_HeaderParameter_ImageParameter_PreservesData()
    {
        // Arrange
        var originalParam = new ImageParameter
        {
            Image  = new ImageObject
            {
                Reference = new MediaReference
                {
                    Key = "https://example.com/image.jpg",
                    Type = MediaReferenceType.Link
                }
            }
        };
        
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());
        
        // Act
        var json = JsonSerializer.Serialize<IHeaderParameter>(originalParam, options);
        var deserializedParam = JsonSerializer.Deserialize<IHeaderParameter>(json, options);
        
        // Assert
        deserializedParam.Should().BeOfType<ImageParameter>();
        var imageParam = deserializedParam as ImageParameter;
        imageParam!.Image.Reference.Key.Should().Be(originalParam.Image.Reference.Key);
        imageParam.Image.Reference.Type.Should().Be(originalParam.Image.Reference.Type);
    }
    
    [Fact]
    public void RoundTrip_HeaderParameter_DocumentParameter_PreservesData()
    {
        // Arrange
        var originalParam = new DocumentParameter
        {
            Document = new DocumentObject
            {
                Reference = new MediaReference
                {
                    Key = "https://example.com/doc.pdf",
                    Type = MediaReferenceType.Link
                },
                Filename = "test.pdf"
            }
        };
        
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());
        
        // Act
        var json = JsonSerializer.Serialize<IHeaderParameter>(originalParam, options);
        var deserializedParam = JsonSerializer.Deserialize<IHeaderParameter>(json, options);
        
        // Assert
        deserializedParam.Should().BeOfType<DocumentParameter>();
        var docParam = deserializedParam as DocumentParameter;
        docParam!.Document.Reference.Key.Should().Be(originalParam.Document.Reference.Key);
        docParam.Document.Reference.Type.Should().Be(originalParam.Document.Reference.Type);
    }

    [Fact]
    public void RoundTrip_HeaderParameter_VideoParameter_PreservesData()
    {
        // Arrange
        var originalParam = new VideoParameter
        {
            Video = new VideoObject
            {
                Reference = new MediaReference
                {
                    Key = "https://example.com/video.mp4",
                    Type = MediaReferenceType.Link

                }
            }
        };
        
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());
        
        // Act
        
        var json = JsonSerializer.Serialize<IHeaderParameter>(originalParam, options);
        var deserializedParam = JsonSerializer.Deserialize<IHeaderParameter>(json, options);
        
        // Assert
        
        deserializedParam.Should().BeOfType<VideoParameter>();
        var videoParam = deserializedParam as VideoParameter;
        videoParam!.Video.Reference.Key.Should().Be(originalParam.Video.Reference.Key);
        videoParam.Video.Reference.Type.Should().Be(originalParam.Video.Reference.Type);
    }
    
    [Fact]
    public void RoundTrip_HeaderParameter_TextParameter_PreservesData()
    {
        // Arrange
        var originalParam = new TextParameter
        {
            Text = "Welcome Message"
        };
        
        var options = GetJsonOptions();
        options.Converters.Add(new HeaderParameterConverter());
        
        // Act
        var json = JsonSerializer.Serialize<IHeaderParameter>(originalParam, options);
        var deserializedParam = JsonSerializer.Deserialize<IHeaderParameter>(json, options);
        
        // Assert
        deserializedParam.Should().BeOfType<TextParameter>();
        var textParam = deserializedParam as TextParameter;
        textParam!.Text.Should().Be(originalParam.Text);
    }
    
    #endregion
}