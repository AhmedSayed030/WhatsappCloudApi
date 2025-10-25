using WhatsappCloudApi.JsonConverters.Factors;
using WhatsappCloudApi.Messages.Objects.Contracts;

namespace WhatsappCloudApi.Messages;

/// <summary>
/// Represents a WhatsApp video message.
/// </summary>
/// <remarks>
/// This class handles video content that can be sent via the WhatsApp Cloud API.
/// </remarks>
public class VideoMessage() : Message(MessageType.Video) , IMessageIncludesMedia
{
    /// <summary>
    /// Gets or sets the video object containing video media information.
    /// </summary>
    /// <remarks>
    /// Contains details about the video such as media ID, caption, and other metadata.
    /// </remarks>
    [JsonConverter(typeof(MediaObjectBaseConverterFactory))]
    [JsonPropertyName("video")] 
    public VideoObject Video { get; set; } = new();
}