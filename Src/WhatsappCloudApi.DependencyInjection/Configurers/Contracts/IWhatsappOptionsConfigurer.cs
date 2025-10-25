namespace WhatsappCloudApi.DependencyInjection.Configurers.Contracts;

/// <summary>
/// Interface for configuring the Whatsapp API options using a fluent API.
/// </summary>
public interface IWhatsappOptionsConfigurer
{
    /// <summary>
    /// Sets the Whatsapp API version.
    /// </summary>
    /// <param name="version">The version of the Whatsapp API to use.</param>
    /// <returns>The configurer instance for method chaining.</returns>
    IWhatsappOptionsConfigurer SetVersion(string version);
    
    /// <summary>
    /// Sets the Whatsapp phone ID.
    /// </summary>
    /// <param name="phoneId">The ID of the phone number to use for Whatsapp messaging.</param>
    /// <returns>The configurer instance for method chaining.</returns>
    IWhatsappOptionsConfigurer SetPhoneId(string phoneId);
    
    /// <summary>
    /// Sets the access token for authenticating with the Whatsapp API.
    /// </summary>
    /// <param name="accessToken">The authentication token for the Whatsapp API.</param>
    /// <returns>The configurer instance for method chaining.</returns>
    IWhatsappOptionsConfigurer SetAccessToken(string accessToken);
}