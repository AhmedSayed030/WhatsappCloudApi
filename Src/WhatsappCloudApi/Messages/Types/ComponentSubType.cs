namespace WhatsappCloudApi.Messages.Types;

/// <summary>
/// Defines the available WhatsApp Cloud API component sub-types that can be used within messages.
/// These sub-types determine the behavior of interactive components in WhatsApp messages.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ComponentSubType
{
    /// <summary>
    /// A quick reply component that allows users to respond with a simple tap.
    /// </summary>
    [JsonStringEnumMemberName("quick_reply")]
    QuickReply,
    
    /// <summary>
    /// A URL component that redirects users to an external website when tapped.
    /// </summary>
    [JsonStringEnumMemberName("url")]
    Url,
    
    /// <summary>
    /// A catalog component that displays product catalog information.
    /// </summary>
    [JsonStringEnumMemberName("catalog")]
    Catalog
}