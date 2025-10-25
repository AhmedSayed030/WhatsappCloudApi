namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents a language object used in WhatsApp Cloud API messages.
/// </summary>
public class LanguageObject
{
    /// <summary>
    /// Gets or sets the language code.
    /// </summary>
    /// <remarks>
    /// This represents the language identifier according to WhatsApp Cloud API specifications.
    /// Examples include "en_US", "es_ES", etc.
    /// </remarks>
    [JsonPropertyName("code")]
    public string Code { get; set; } = null!;
}