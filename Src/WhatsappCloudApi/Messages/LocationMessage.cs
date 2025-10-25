


namespace WhatsappCloudApi.Messages;

/// <summary>
/// Represents a WhatsApp message containing location information.
/// </summary>
/// <remarks>
/// This class is used to send geographical location data through the WhatsApp Cloud API.
/// </remarks>
public class LocationMessage() : Message(MessageType.Location)
{
    /// <summary>
    /// Gets or initializes the location information for this message.
    /// </summary>
    /// <value>
    /// An instance of <see cref="LocationObject"/> containing coordinates and location details.
    /// </value>
    [JsonPropertyName("location")]
    public LocationObject Location { get; init; } = new();
}