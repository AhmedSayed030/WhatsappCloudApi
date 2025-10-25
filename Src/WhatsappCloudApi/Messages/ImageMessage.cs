using WhatsappCloudApi.JsonConverters.Factors;
using WhatsappCloudApi.Messages.Objects.Contracts;

namespace WhatsappCloudApi.Messages;

/// <summary>
/// Represents a WhatsApp image message.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="Message"/> with type <see cref="MessageType.Image"/> 
/// and implements <see cref="IMessageIncludesMedia"/> to support image media content.
/// </remarks>
public class ImageMessage() : Message(MessageType.Image) , IMessageIncludesMedia
{
    /// <summary>
    /// Gets or initializes the image object associated with this message.
    /// </summary>
    /// <value>
    /// An <see cref="ImageObject"/> containing the image data and properties.
    /// </value>
    [JsonConverter(typeof(MediaObjectBaseConverterFactory))]
    [JsonPropertyName("image")]
    public ImageObject Image { get; init; } = new();
}