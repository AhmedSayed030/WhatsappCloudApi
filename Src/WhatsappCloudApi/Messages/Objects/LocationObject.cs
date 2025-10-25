namespace WhatsappCloudApi.Messages.Objects;

/// <summary>
/// Represents a geographical location object for WhatsApp Cloud API messages.
/// This class encapsulates latitude, longitude, and optional name and address information.
/// </summary>
public class LocationObject
{
    /// <summary>
    /// Gets or sets the latitude coordinate of the location.
    /// </summary>
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }
    
    /// <summary>
    /// Gets or sets the longitude coordinate of the location.
    /// </summary>
    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }
    
    /// <summary>
    /// Gets or sets the name of the location. This property is optional.
    /// The property will be ignored when serializing if the value is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    
    /// <summary>
    /// Gets or sets the address of the location. This property is optional.
    /// The property will be ignored when serializing if the value is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("address")]
    public string? Address { get; set; }
}