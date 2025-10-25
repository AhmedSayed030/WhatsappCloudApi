using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Messages.Objects.Parameters;

/// <summary>
/// Represents a parameter for currency information in WhatsApp Cloud API messages.
/// This parameter can be used in both headers and bodies of messages.
/// </summary>
public class CurrencyParameter() : ParameterBase<ParameterType>(ParameterType.Currency) ,IHeaderParameter, IBodyParameter
{
    /// <summary>
    /// Gets or initializes the currency information object.
    /// </summary>
    [JsonPropertyName("currency")]
    public CurrencyObject Currency { get; init; } = new();
    
    /// <summary>
    /// Initializes a new instance of the <see cref="CurrencyParameter"/> class with specified currency details.
    /// </summary>
    /// <param name="amount">The currency amount.</param>
    /// <param name="code">The currency code (e.g., USD, EUR).</param>
    /// <param name="fallbackValue">The fallback text to display if the currency formatting fails.</param>
    public CurrencyParameter(decimal amount, string code, string fallbackValue) : this()
    {
        Currency.Amount = amount;
        Currency.Code = code;
        Currency.FallbackValue = fallbackValue;
    }
}