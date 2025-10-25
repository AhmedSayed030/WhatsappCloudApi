namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents a date and time object for WhatsApp Cloud API messages.
/// </summary>
public class DateTimeObject
{
    /// <summary>
    /// Gets or sets the date and time value that will be used as a fallback.
    /// This is the value that will be displayed when the message is received.
    /// </summary>
    [JsonPropertyName("fallback_value")]
    public string DateTime { get; set; } = null!;
}