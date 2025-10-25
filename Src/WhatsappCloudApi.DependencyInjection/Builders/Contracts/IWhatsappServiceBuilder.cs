using WhatsappCloudApi.Services.Contracts;

namespace WhatsappCloudApi.DependencyInjection.Builders.Contracts;

/// <summary>
/// Represents a builder for configuring and creating Whatsapp service instances.
/// Implements both synchronous and asynchronous disposal patterns.
/// </summary>
public interface IWhatsappServiceBuilder : IDisposable , IAsyncDisposable
{
    /// <summary>
    /// Sets the API version to use for Whatsapp Cloud API requests.
    /// </summary>
    /// <param name="version">The API version string.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    IWhatsappServiceBuilder SetVersion(string version);
    
    /// <summary>
    /// Sets the phone number ID to use for Whatsapp Cloud API requests.
    /// </summary>
    /// <param name="phoneId">The phone number ID string.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    IWhatsappServiceBuilder SetPhoneId(string phoneId);
    
    /// <summary>
    /// Sets the access token for authentication with the Whatsapp Cloud API.
    /// </summary>
    /// <param name="accessToken">The access token string.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    IWhatsappServiceBuilder SetAccessToken(string accessToken);

    /// <summary>
    /// Builds and returns a service instance of the specified type.
    /// </summary>
    /// <typeparam name="TService">The type of service to build, which must implement IWhatsappServiceBase.</typeparam>
    /// <returns>An instance of the specified service type.</returns>
    TService BuildService<TService>()
        where TService : IWhatsappServiceBase;

    /// <summary>
    /// Gets the underlying service provider that manages service instances.
    /// </summary>
    IServiceProvider ServiceProvider { get; }
}