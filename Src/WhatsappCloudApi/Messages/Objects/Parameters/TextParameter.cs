using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Messages.Objects.Parameters;

/// <summary>
/// Represents a text parameter for WhatsApp Cloud API messages.
/// This class can be used both as a header parameter and a body parameter.
/// </summary>
public class TextParameter() : ParameterBase<ParameterType>(ParameterType.Text), IHeaderParameter , IBodyParameter
{
    /// <summary>
    /// Gets or sets the text content of the message.
    /// </summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = null!;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="TextParameter"/> class with specified text.
    /// </summary>
    /// <param name="text">The text content to be used in the message.</param>
    public TextParameter(string text) : this()
    {
        Text = text;
    }
}