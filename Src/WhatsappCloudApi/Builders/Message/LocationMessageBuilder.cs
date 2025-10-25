namespace WhatsappCloudApi.Builders.Message;

/// <summary>
/// Builder class for creating location messages in WhatsApp Cloud API.
/// Implements the builder pattern for constructing LocationMessage objects.
/// </summary>
public class LocationMessageBuilder : MessageBuilderBase<LocationMessageBuilder, LocationMessage>
{
    /// <summary>
    /// Creates a new instance of LocationMessageBuilder.
    /// </summary>
    /// <returns>A new LocationMessageBuilder instance.</returns>
    public static LocationMessageBuilder Create()
    {
        return new LocationMessageBuilder();
    }

    /// <summary>
    /// Sets the latitude of the location.
    /// </summary>
    /// <param name="latitude">The latitude value as a double.</param>
    /// <returns>The same LocationMessageBuilder instance for method chaining.</returns>
    public LocationMessageBuilder Latitude(double latitude)
    {
        Message.Location.Latitude = latitude;
        return this;
    }
    
    /// <summary>
    /// Sets the longitude of the location.
    /// </summary>
    /// <param name="longitude">The longitude value as a double.</param>
    /// <returns>The same LocationMessageBuilder instance for method chaining.</returns>
    public LocationMessageBuilder Longitude(double longitude)
    {
        Message.Location.Longitude = longitude;
        return this;
    }
    
    /// <summary>
    /// Sets the name of the location.
    /// </summary>
    /// <param name="name">The name of the location as a string.</param>
    /// <returns>The same LocationMessageBuilder instance for method chaining.</returns>
    public LocationMessageBuilder Name(string name)
    {
        Message.Location.Name = name;
        return this;
    }
    
    /// <summary>
    /// Sets the address of the location.
    /// </summary>
    /// <param name="address">The address of the location as a string.</param>
    /// <returns>The same LocationMessageBuilder instance for method chaining.</returns>
    public LocationMessageBuilder Address(string address)
    {
        Message.Location.Address = address;
        return this;
    }
}