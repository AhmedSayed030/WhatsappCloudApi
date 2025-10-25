using System.Text.Json;
using FluentAssertions;
using WhatsappCloudApi.JsonConverters;
using WhatsappCloudApi.Messages.Objects.Components;
using WhatsappCloudApi.Messages.Types;

namespace WhatsappCloudApi.Tests.JsonConverters;

public class ComponentBaseJsonConverterTests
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
    public void Read_WithHeaderType_ReturnsHeaderComponentInstance()
    {
        // Arrange
        var json = @"{""type"":""header"",""parameters"":[{""type"":""text"",""text"":""Welcome Message""}]}";
        var options = GetJsonOptions();
        options.Converters.Add(new ComponentBaseJsonConverter());

        // Act
        var result = JsonSerializer.Deserialize<ComponentBase>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<HeaderComponent>();
        result.Type.Should().Be(ComponentType.Header);
    }

    [Fact]
    public void Read_WithBodyType_ReturnsBodyComponentInstance()
    {
        // Arrange
        var json = @"{""type"":""body"",""parameters"":[{""type"":""text"",""text"":""Hello world""}]}";
        var options = GetJsonOptions();
        options.Converters.Add(new ComponentBaseJsonConverter());

        // Act
        var result = JsonSerializer.Deserialize<ComponentBase>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<BodyComponent>();
        result.Type.Should().Be(ComponentType.Body);
    }

    [Fact]
    public void Read_WithButtonType_ReturnsButtonComponentInstance()
    {
        // Arrange
        var json = @"{""type"":""button"",""sub_type"":""quick_reply"",""index"": 0,""parameters"":[{""type"":""payload""}]}";
        var options = GetJsonOptions();
        options.Converters.Add(new ComponentBaseJsonConverter());
        
        // Act
        var result = JsonSerializer.Deserialize<ComponentBase>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<ButtonComponent>();
        result.Type.Should().Be(ComponentType.Button);
    }

    [Fact]
    public void Read_WithMissingTypeProperty_ThrowsJsonException()
    {
        // Arrange
        var json = @"{""parameters"":[{""type"":""text"",""text"":""Hello world!""}]}";
        var options = GetJsonOptions();
        options.Converters.Add(new ComponentBaseJsonConverter());
        
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<ComponentBase>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Missing type discriminator");
    }

    [Fact]
    public void Read_WithUnknownComponentType_ThrowsJsonException()
    {
        // Arrange
        var json = @"{""type"":""unknown"",""parameters"":[{""type"":""text"",""text"":""Hello world!""}]}";
        var options = GetJsonOptions();
        options.Converters.Add(new ComponentBaseJsonConverter());
        
        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<ComponentBase>(json, options))
            .Should().Throw<JsonException>()
            .WithMessage("Unknown component type: Unknown");
    }

    #endregion

    #region RoundTrip Tests
    
    [Fact]
    public void RoundTrip_HeaderComponent_PreservesData()
    {
        // Arrange
        var headerComponent = new HeaderComponent();

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<ComponentBase>(headerComponent, options);
        var deserializedComponent = JsonSerializer.Deserialize<ComponentBase>(json, options);

        // Assert
        deserializedComponent.Should().BeOfType<HeaderComponent>();
        var component = deserializedComponent as HeaderComponent;
        component!.Type.Should().Be(ComponentType.Header);
    }
    
    [Fact]
    public void RoundTrip_BodyComponent_PreservesData()
    {
        // Arrange
        var bodyComponent = new BodyComponent();

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<ComponentBase>(bodyComponent, options);
        var deserializedComponent = JsonSerializer.Deserialize<ComponentBase>(json, options);

        // Assert
        deserializedComponent.Should().BeOfType<BodyComponent>();
        var component = deserializedComponent as BodyComponent;
        component!.Type.Should().Be(ComponentType.Body);
    }
    
    [Fact]
    public void RoundTrip_ButtonComponent_PreservesData()
    {
        // Arrange
        var buttonComponent = new ButtonComponent();

        var options = GetJsonOptions();
        options.Converters.Add(new MessageJsonConverter());

        // Act
        var json = JsonSerializer.Serialize<ComponentBase>(buttonComponent, options);
        var deserializedComponent = JsonSerializer.Deserialize<ComponentBase>(json, options);

        // Assert
        deserializedComponent.Should().BeOfType<ButtonComponent>();
        var component = deserializedComponent as ButtonComponent;
        component!.Type.Should().Be(ComponentType.Button);
    }

    #endregion
}