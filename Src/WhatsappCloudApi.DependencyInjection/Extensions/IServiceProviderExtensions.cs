using Microsoft.Extensions.DependencyInjection;
using WhatsappCloudApi.DependencyInjection.Configurers.Contracts;

namespace WhatsappCloudApi.DependencyInjection.Extensions;

/// <summary>
/// Extension methods for <see cref="IServiceProvider"/> related to WhatsappCloudApi functionality.
/// </summary>
public static class IServiceProviderExtensions
{
    /// <summary>
    /// Gets the WhatsApp options configurer from the service provider.
    /// </summary>
    /// <param name="serviceProvider">The service provider to retrieve the configurer from.</param>
    /// <returns>An instance of <see cref="IWhatsappOptionsConfigurer"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the service is not registered in the DI container.</exception>
    public static IWhatsappOptionsConfigurer GetWhatsappOptionsConfigurer(this IServiceProvider serviceProvider)
    {
        return serviceProvider.GetRequiredService<IWhatsappOptionsConfigurer>();
    }
}