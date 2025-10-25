using WhatsappCloudApi.JsonConverters;

namespace WhatsappCloudApi.Messages.Objects.Components;

/// <summary>
/// Base class for all WhatsApp Cloud API message components.
/// Components are UI elements that can be included in WhatsApp messages.
/// </summary>
/// <remarks>
/// This class uses a custom JSON converter to properly serialize/deserialize derived component types.
/// </remarks>
[JsonConverter(typeof(ComponentBaseJsonConverter))]
public abstract class ComponentBase(ComponentType type)
{
    /// <summary>
    /// Gets the type of the component.
    /// </summary>
    /// <value>
    /// The component type as defined in the WhatsApp Cloud API.
    /// </value>
    [JsonPropertyName("type")]
    public ComponentType Type { get; } = type;
}