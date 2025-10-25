using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using FluentAssertions.Json;
using Newtonsoft.Json.Linq;
using WhatsappCloudApi.JsonConverters;
using WhatsappCloudApi.Messages.Objects;
using WhatsappCloudApi.Messages.Objects.MediaReference;
using WhatsappCloudApi.Messages.Types;

namespace WhatsappCloudApi.Tests.JsonConverters;

public class MediaObjectTypedConverterTests
{
    private JsonSerializerOptions GetJsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
    }

    private JToken ParseJson(string json)
    {
        return JToken.Parse(json);
    }

    private class BasicMediaObject : MediaObjectBase;
    private class TestMediaObject : MediaObjectBase
    {
        [JsonPropertyName("custom_field")]
        public string CustomField { get; set; } = null!;

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }


    #region Read Tests

    [Fact]
    public void Read_BasicMediaObject_WithIdReference_ReturnsCorrectObject()
    {
        // Arrange
        var json = @"{""id"":""media123""}";
        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<BasicMediaObject>());
        
        // Act
        var result = JsonSerializer.Deserialize<BasicMediaObject>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Reference.Should().NotBeNull();
        result.Reference.Key.Should().Be("media123");
        result.Reference.Type.Should().Be(MediaReferenceType.Id);
    }
    
    [Fact]
    public void Read_BasicMediaObject_WithLinkReference_ReturnsCorrectObject()
    {
        // Arrange
        var json = @"{""link"":""https://example.com/media.jpg""}";
        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<BasicMediaObject>());
        
        // Act
        var result = JsonSerializer.Deserialize<BasicMediaObject>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Reference.Should().NotBeNull();
        result.Reference.Key.Should().Be("https://example.com/media.jpg");
        result.Reference.Type.Should().Be(MediaReferenceType.Link);
    }
    
    [Fact]
    public void Read_WithIdReference_ReturnsCorrectObject()
    {
        // Arrange
        var json = @"{""id"":""media123"",""custom_field"":""test value"",""count"":42}";
        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<TestMediaObject>());
        
        // Act
        var result = JsonSerializer.Deserialize<TestMediaObject>(json, options);
        
        // Assert
        result.Should().NotBeNull();
        result.Reference.Should().NotBeNull();
        result.Reference.Key.Should().Be("media123");
        result.Reference.Type.Should().Be(MediaReferenceType.Id);
        result.CustomField.Should().Be("test value");
        result.Count.Should().Be(42);
    }

    [Fact]
    public void Read_WithLinkReference_ReturnsCorrectObject()
    {
        // Arrange
        var json = @"{""link"":""https://example.com/media.jpg"",""custom_field"":""link test"",""count"":10}";
        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<TestMediaObject>());
        
        // Act
        var result = JsonSerializer.Deserialize<TestMediaObject>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Reference.Should().NotBeNull();
        result.Reference.Key.Should().Be("https://example.com/media.jpg");
        result.Reference.Type.Should().Be(MediaReferenceType.Link);
        result.CustomField.Should().Be("link test");
        result.Count.Should().Be(10);
    }

    [Fact]
    public void Read_WithoutIdOrLink_ThrowsJsonException()
    {
        // Arrange
        var json = @"{""custom_field"":""missing reference"",""count"":5}";
        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<TestMediaObject>());
             
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<TestMediaObject>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Expected either 'id' or 'link' property.");
    }
         
    [Fact]
    public void Read_WithMissingOptionalProperties_SkipsProperties()
    {
        // Arrange
        var json = @"{""id"":""media789""}";
        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<TestMediaObject>());
        
        // Act
        var result = JsonSerializer.Deserialize<TestMediaObject>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Reference.Key.Should().Be("media789");
        result.CustomField.Should().BeNull();
        result.Count.Should().Be(0); 
    }

    #endregion

    #region Write Tests

    [Fact]
    public void Write_BasicMediaObject_WithIdReference_SerializesCorrectly()
    {
        // Arrange
        var mediaObject = new BasicMediaObject
        {
            Reference = new MediaReference
            {
                Key = "media123",
                Type = MediaReferenceType.Id
            }
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<BasicMediaObject>());
        
        // Act
        var json = JsonSerializer.Serialize(mediaObject, options);

        // Assert
        var expectedJson = @"{""id"":""media123""}";
        ParseJson(json).Should().BeEquivalentTo(ParseJson(expectedJson));
    }
    
    [Fact]
    public void Write_WithIdReference_SerializesCorrectly()
    {
        // Arrange
        var mediaObject = new TestMediaObject
        {
            Reference = new MediaReference
            {
                Key = "media123",
                Type = MediaReferenceType.Id
            },
            CustomField = "test value",
            Count = 42
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<TestMediaObject>());
        
        // Act
        var json = JsonSerializer.Serialize(mediaObject, options);
        
        // Assert
        var expectedJson = @"{""id"":""media123"",""custom_field"":""test value"",""count"":42}";
        ParseJson(json).Should().BeEquivalentTo(ParseJson(expectedJson));
    }

    [Fact]
    public void Write_WithLinkReference_SerializesCorrectly()
    {
        // Arrange
        var mediaObject = new TestMediaObject
        {
            Reference = new MediaReference
            {
                Key = "https://example.com/media.jpg",
                Type = MediaReferenceType.Link
            },
            CustomField = "link test",
            Count = 10
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<TestMediaObject>());
        
        // Act
        var json = JsonSerializer.Serialize(mediaObject, options);

        // Assert
        var expectedJson = @"{""link"":""https://example.com/media.jpg"",""custom_field"":""link test"",""count"":10}";
        ParseJson(json).Should().BeEquivalentTo(ParseJson(expectedJson));
    }

    #endregion

    #region RoundTrip Tests
    
    
    [Fact]
    public void RoundTrip_BasicMediaObject_PreservesData()
    {
        // Arrange
        var originalObject = new BasicMediaObject
        {
            Reference = new MediaReference
            {
                Key = "media123",
                Type = MediaReferenceType.Id
            }
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<BasicMediaObject>());

        // Act
        var json = JsonSerializer.Serialize(originalObject, options);
        var deserializedObject = JsonSerializer.Deserialize<BasicMediaObject>(json, options);

        // Assert
        deserializedObject.Should().NotBeNull();
        deserializedObject.Reference.Key.Should().Be(originalObject.Reference.Key);
        deserializedObject.Reference.Type.Should().Be(originalObject.Reference.Type);
    }

    [Fact]
    public void RoundTrip_PreservesData()
    {
        // Arrange
        var originalObject = new TestMediaObject
        {
            Reference = new MediaReference
            {
                Key = "media123",
                Type = MediaReferenceType.Id
            },
            CustomField = "test value",
            Count = 42
        };

        var options = GetJsonOptions();
        options.Converters.Add(new MediaObjectTypedConverter<TestMediaObject>());

        // Act
        var json = JsonSerializer.Serialize(originalObject, options);
        var deserializedObject = JsonSerializer.Deserialize<TestMediaObject>(json, options);

        // Assert
        deserializedObject.Should().NotBeNull();
        deserializedObject.Reference.Key.Should().Be(originalObject.Reference.Key);
        deserializedObject.Reference.Type.Should().Be(originalObject.Reference.Type);
        deserializedObject.CustomField.Should().Be(originalObject.CustomField);
        deserializedObject.Count.Should().Be(originalObject.Count);
    }
    

    #endregion
}