namespace WhatsappCloudApi.Messages.Types;

/// <summary>
/// Defines the different types of parameters that can be used in WhatsApp Cloud API messages.
/// Each type corresponds to a specific format of content that can be included in template messages.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ParameterType
{
    /// <summary>
    /// Represents a currency parameter, used for displaying monetary values.
    /// </summary>
    [JsonStringEnumMemberName("currency")]
    Currency,
    
    /// <summary>
    /// Represents a date and time parameter, used for displaying temporal information.
    /// </summary>
    [JsonStringEnumMemberName("date_time")]
    DateTime,
    
    /// <summary>
    /// Represents a document parameter, used for attaching document files.
    /// </summary>
    [JsonStringEnumMemberName("document")]
    Document,
    
    /// <summary>
    /// Represents an image parameter, used for including images in messages.
    /// </summary>
    [JsonStringEnumMemberName("image")]
    Image,
    
    /// <summary>
    /// Represents a text parameter, used for including dynamic text content.
    /// </summary>
    [JsonStringEnumMemberName("text")]
    Text,
    
    /// <summary>
    /// Represents a video parameter, used for including video content.
    /// </summary>
    [JsonStringEnumMemberName("video")]
    Video,
    
    /// <summary>
    /// Represents a button parameter, used for interactive elements.
    /// </summary>
    [JsonStringEnumMemberName("button")]
    Button
}