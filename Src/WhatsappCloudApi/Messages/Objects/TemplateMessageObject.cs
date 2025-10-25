using WhatsappCloudApi.Messages.Objects.Components;

namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents a template message object for the WhatsApp Cloud API.
/// This class is used to define a message template with its name, language, 
/// namespace, and components.
/// </summary>
public class TemplateMessageObject
{
    /// <summary>
    /// Gets or sets the name of the message template.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;
    
    /// <summary>
    /// Gets or initializes the language information for the template message.
    /// </summary>
    [JsonPropertyName("language")]
    public LanguageObject Language { get; init; } = new();
    
    /// <summary>
    /// Gets or sets the namespace of the message template.
    /// This property is ignored when writing JSON if the value is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; set; }
    
    /// <summary>
    /// Gets or initializes the list of components used in the template message.
    /// Components can include headers, bodies, buttons, etc.
    /// </summary>
    [JsonPropertyName("components")]
    public List<ComponentBase> Components { get; init; } = [];
}