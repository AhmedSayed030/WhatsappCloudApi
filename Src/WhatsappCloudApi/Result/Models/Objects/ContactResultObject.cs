namespace WhatsappCloudApi.Result.Models.Objects;

/// <summary>
/// Represents a contact object returned by the WhatsApp Cloud API.
/// This class contains information about a WhatsApp contact.
/// </summary>
public class ContactResultObject
{
    /// <summary>
    /// Gets or sets the input value used to identify the contact.
    /// This is typically the phone number or contact identifier provided in the request.
    /// </summary>
    [JsonPropertyName("input")]
    public string Input { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the WhatsApp ID (wa_id) of the contact.
    /// This is a unique identifier for the contact within the WhatsApp platform.
    /// </summary>
    [JsonPropertyName("wa_id")]
    public string WaId { get; set; } = null!;
}