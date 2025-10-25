using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Messages.Objects.Parameters;

/// <summary>
/// Represents a date-time parameter for WhatsApp Cloud API messages.
/// This class encapsulates date and time information that can be used in message templates.
/// </summary>
public class DateTimeParameter() : ParameterBase<ParameterType>(ParameterType.DateTime), IBodyParameter
{
    /// <summary>
    /// Gets or initializes the date and time object containing the actual date-time value.
    /// </summary>
    [JsonPropertyName("date_time")]
    public DateTimeObject DateTime { get; init; } = new();
    
    /// <summary>
    /// Initializes a new instance of the <see cref="DateTimeParameter"/> class with a specific date-time value.
    /// </summary>
    /// <param name="dateTime">The date-time string to set.</param>
    public DateTimeParameter(string dateTime) : this()
    {
        DateTime.DateTime = dateTime;
    }
}