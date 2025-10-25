namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents a document message object for the WhatsApp Cloud API.
/// This class extends <see cref="MediaObjectWithCaption"/> to include document-specific properties.
/// </summary>
public class DocumentObject : MediaObjectWithCaption
{
    /// <summary>
    /// Gets or sets the filename of the document.
    /// </summary>
    /// <remarks>
    /// This property is optional and will be excluded from JSON serialization when null.
    /// </remarks>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filename")]
    public string? Filename { get; set; }
    
}