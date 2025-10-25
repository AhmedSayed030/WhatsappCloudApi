namespace WhatsappCloudApi.Result.Models.Objects;

/// <summary>
/// Represents error data received from the WhatsApp Cloud API.
/// This class encapsulates error information returned during API operations.
/// </summary>
public class ErrorDataObject
{
    /// <summary>
    /// Gets or sets the messaging product identifier.
    /// This typically identifies the WhatsApp messaging service.
    /// </summary>
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the detailed error message or explanation.
    /// Contains specific information about what caused the error.
    /// </summary>
    [JsonPropertyName("details")]
    public string Details { get; set; } = null!;
}