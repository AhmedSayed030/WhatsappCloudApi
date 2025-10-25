using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Messages.Objects.Parameters;

/// <summary>
/// Represents a parameter for buttons in WhatsApp Cloud API.
/// Implements the <see cref="IButtonParameter"/> interface.
/// </summary>
public class ButtonParameter : ParameterBase<ButtonParameterType> ,IButtonParameter
{
    /// <summary>
    /// Gets or sets the payload for the button.
    /// This is used for quick reply buttons to identify which button was clicked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payload")]
    public string? Payload { get; set; }
    
    /// <summary>
    /// Gets or sets the text to be displayed on the button.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ButtonParameter"/> class.
    /// </summary>
    public ButtonParameter()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ButtonParameter"/> class with specified parameters.
    /// </summary>
    /// <param name="type">The type of the button parameter.</param>
    /// <param name="payload">The payload for the button.</param>
    /// <param name="text">The text to be displayed on the button.</param>
    public ButtonParameter(ButtonParameterType type, string? payload, string? text) : base(type)
    {
        Payload = payload;
        Text = text;
    }
}