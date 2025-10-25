namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents a currency object for WhatsApp Cloud API messages.
/// Used for formatting and displaying currency values in messages.
/// </summary>
public class CurrencyObject
{
    /// <summary>
    /// Gets or sets the amount value.
    /// The value is represented as amount × 1000 (e.g., $10.99 is represented as 10990).
    /// </summary>
    [JsonPropertyName("amount_1000")]
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Gets or sets the currency code.
    /// This should be a three-letter ISO 4217 currency code (e.g., USD, EUR).
    /// </summary>
    [JsonPropertyName("code")]
    public string Code { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the fallback value as a formatted string.
    /// This is used when currency formatting is not available for the specified currency.
    /// </summary>
    [JsonPropertyName("fallback_value")]
    public string FallbackValue { get; set; } = null!;
}