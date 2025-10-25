using WhatsappCloudApi.JsonConverters.Factors;
using WhatsappCloudApi.Messages.Objects.Contracts;

namespace WhatsappCloudApi.Messages;

/// <summary>
/// Represents an audio message that can be sent through the WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// This class inherits from the base Message class with the Audio message type
/// and implements the IMessageIncludesMedia interface to indicate it contains media content.
/// </remarks>
public class AudioMessage() : Message(MessageType.Audio) , IMessageIncludesMedia
{
    /// <summary>
    /// Gets or initializes the audio content of the message.
    /// </summary>
    /// <value>
    /// An AudioObject containing the audio data and metadata.
    /// </value>
    [JsonConverter(typeof(MediaObjectBaseConverterFactory))]
    [JsonPropertyName("audio")]
    public AudioObject Audio { get; init; } = new();
}