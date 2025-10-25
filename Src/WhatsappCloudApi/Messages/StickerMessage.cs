using WhatsappCloudApi.JsonConverters.Factors;
using WhatsappCloudApi.Messages.Objects.Contracts;

namespace WhatsappCloudApi.Messages;

/// <summary>
/// Represents a sticker message in WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="Message"/> and implements <see cref="IMessageIncludesMedia"/>
/// to enable sending sticker media through WhatsApp.
/// </remarks>
public class StickerMessage() : Message(MessageType.Sticker) , IMessageIncludesMedia
{
    /// <summary>
    /// Gets or initializes the sticker object that contains the sticker media information.
    /// </summary>
    /// <value>
    /// The <see cref="StickerObject"/> containing properties related to the sticker media.
    /// </value>
    [JsonConverter(typeof(MediaObjectBaseConverterFactory))]
    [JsonPropertyName("sticker")]
    public StickerObject Sticker { get; init; } = new();
    
}