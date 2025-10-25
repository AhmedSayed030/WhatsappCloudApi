using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Messages.Objects.Components;

/// <summary>
/// Represents a header component for Whatsapp Cloud API messages.
/// Header components are used to provide titles or introductory content in messages.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="ComponentBase"/> and is initialized with the type <see cref="ComponentType.Header"/>.
/// </remarks>
public class HeaderComponent() : ComponentBase(ComponentType.Header)
{
    /// <summary>
    /// Gets or initializes the list of header parameters.
    /// These parameters define the content displayed in the header component.
    /// </summary>
    /// <value>A collection of objects implementing the <see cref="IHeaderParameter"/> interface.</value>
    [JsonPropertyName("parameters")]
    public List<IHeaderParameter> Parameters { get; init; } = [];
}