using WhatsappCloudApi.DependencyInjection.Builders.Contracts;
using WhatsappCloudApi.Meta.DependencyInjection.Helpers;

namespace WhatsappCloudApi.Meta.DependencyInjection.Extensions;

public static class WhatsappCloudApiBuilderExtensions
{
    /// <summary>
    /// Adds WhatsApp messaging service with default URL helper implementation.
    /// </summary>
    /// <returns>The builder instance for method chaining.</returns>
    public static IWhatsappCloudApiBuilder AddMessagingService(this IWhatsappCloudApiBuilder builder)
    {
        return builder.AddMessagingService<DependencyMessageServiceUrlHelper>();
    }
    
    /// <summary>
    /// Adds WhatsApp messaging service with default URL helper implementation.
    /// </summary>
    /// <returns>The builder instance for method chaining.</returns>
    public static IWhatsappCloudApiBuilder AddMediaService(this IWhatsappCloudApiBuilder builder)
    {
        return builder.AddMediaService<DependencyMediaServiceUrlHelper>();
    }
}