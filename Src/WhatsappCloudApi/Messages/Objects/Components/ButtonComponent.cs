using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Messages.Objects.Components;

/// <summary>
/// Represents a button component in a WhatsApp message.
/// This component is used to create interactive buttons within messages.
/// </summary>
public class ButtonComponent() : ComponentBase(ComponentType.Button)
{
    /// <summary>
    /// Gets or sets the subtype of the button component.
    /// </summary>
    [JsonPropertyName("sub_type")]
    public ComponentSubType SubType { get; set; }
    
    /// <summary>
    /// Gets or sets the index position of the button.
    /// </summary>
    [JsonPropertyName("index")]
    public int Index { get; set; }
    
    /// <summary>
    /// Gets the collection of parameters for the button.
    /// </summary>
    [JsonPropertyName("parameters")]
    public List<IButtonParameter> Parameters { get; init; } = [];
}