using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Messages.Objects.Components;

/// <summary>
/// Represents the body component of a WhatsApp message.
/// This component is used to define the main content of a message.
/// </summary>
public class BodyComponent() : ComponentBase(ComponentType.Body)
{
    /// <summary>
    /// Gets or initializes the list of parameters for the body component.
    /// Parameters can include text, variables, or other content elements that make up the body.
    /// </summary>
    [JsonPropertyName("parameters")]
    public List<IBodyParameter> Parameters { get; init; } = [];
}