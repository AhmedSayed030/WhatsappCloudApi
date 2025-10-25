using Microsoft.Extensions.Options;
using WhatsappCloudApi.DependencyInjection.Configurers.Contracts;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.DependencyInjection.Configurers;

/// <summary>
/// Configurer for Whatsapp Cloud API options.
/// Provides a fluent interface to configure WhatsappOptions.
/// </summary>
public class WhatsappOptionsConfigurer : IWhatsappOptionsConfigurer
{
    private readonly WhatsappOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="WhatsappOptionsConfigurer"/> class.
    /// </summary>
    /// <param name="options">The options snapshot containing WhatsappOptions configuration.</param>
    public WhatsappOptionsConfigurer(IOptionsSnapshot<WhatsappOptions> options)
    {
        _options = options.Value;
    }
    
    /// <summary>
    /// Sets the API version for WhatsApp Cloud API.
    /// </summary>
    /// <param name="version">The API version string to set.</param>
    /// <returns>The current instance for method chaining.</returns>
    public IWhatsappOptionsConfigurer SetVersion(string version)
    {
        _options.ApiVersion = version;
        return this;
    }
    
    /// <summary>
    /// Sets the phone ID for the WhatsApp Cloud API.
    /// </summary>
    /// <param name="phoneId">The phone ID string to set.</param>
    /// <returns>The current instance for method chaining.</returns>
    public IWhatsappOptionsConfigurer SetPhoneId(string phoneId)
    {
        _options.PhoneId = phoneId;
        return this;
    }
    
    /// <summary>
    /// Sets the access token for the WhatsApp Cloud API.
    /// </summary>
    /// <param name="accessToken">The access token string to set.</param>
    /// <returns>The current instance for method chaining.</returns>
    public IWhatsappOptionsConfigurer SetAccessToken(string accessToken)
    {
        _options.AccessToken = accessToken;
        return this;
    }
}