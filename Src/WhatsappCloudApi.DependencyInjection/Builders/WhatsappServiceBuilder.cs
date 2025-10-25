using Microsoft.Extensions.DependencyInjection;
using WhatsappCloudApi.DependencyInjection.Builders.Contracts;
using WhatsappCloudApi.DependencyInjection.Configurers.Contracts;
using WhatsappCloudApi.DependencyInjection.Extensions;
using WhatsappCloudApi.Services.Contracts;

namespace WhatsappCloudApi.DependencyInjection.Builders;

/// <summary>
/// Provides a builder pattern implementation for configuring and creating WhatsApp service instances.
/// </summary>
public class WhatsappServiceBuilder: IWhatsappServiceBuilder 
{
    private readonly AsyncServiceScope _serviceScope;
    private readonly IWhatsappOptionsConfigurer _whatsappOptionsConfigurer;

    /// <summary>
    /// Gets the service provider from the current async service scope.
    /// </summary>
    public IServiceProvider ServiceProvider => _serviceScope.ServiceProvider;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="WhatsappServiceBuilder"/> class.
    /// </summary>
    /// <param name="serviceProvider">The service provider used to resolve dependencies.</param>
    public WhatsappServiceBuilder(IServiceProvider serviceProvider)
    {
        _serviceScope = serviceProvider.CreateAsyncScope();
        _whatsappOptionsConfigurer = _serviceScope.ServiceProvider.GetWhatsappOptionsConfigurer();
    }
    
    /// <summary>
    /// Sets the WhatsApp API version to be used for requests.
    /// </summary>
    /// <param name="version">The API version string.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public IWhatsappServiceBuilder SetVersion(string version)
    {
        _whatsappOptionsConfigurer.SetVersion(version);
        return this;
    }
    
    /// <summary>
    /// Sets the WhatsApp phone number ID to be used for sending messages.
    /// </summary>
    /// <param name="phoneId">The phone number ID string.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public IWhatsappServiceBuilder SetPhoneId(string phoneId)
    {
        _whatsappOptionsConfigurer.SetPhoneId(phoneId);
        return this;
    }
    
    /// <summary>
    /// Sets the access token to authenticate with the WhatsApp Cloud API.
    /// </summary>
    /// <param name="accessToken">The access token string.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public IWhatsappServiceBuilder SetAccessToken(string accessToken)
    {
        _whatsappOptionsConfigurer.SetAccessToken(accessToken);
        return this;
    }
    
    /// <summary>
    /// Builds and returns a WhatsApp service of the specified type.
    /// </summary>
    /// <typeparam name="TService">The type of WhatsApp service to build.</typeparam>
    /// <returns>An instance of the requested WhatsApp service.</returns>
    public TService BuildService<TService>()
        where TService : IWhatsappServiceBase
    {
        return ServiceProvider.GetRequiredService<TService>();
    }
    
    /// <summary>
    /// Disposes the AsyncServiceScope.
    /// </summary>
    public void Dispose()
    {
        _serviceScope.Dispose();
    }

    /// <summary>
    /// Asynchronously disposes the AsyncServiceScope.
    /// </summary>
    /// <returns>A ValueTask representing the asynchronous operation.</returns>
    public async ValueTask DisposeAsync()
    {
        await _serviceScope.DisposeAsync();
    }
}