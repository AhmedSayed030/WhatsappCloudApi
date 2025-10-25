using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.DependencyInjection.Builders.Contracts;

/// <summary>
/// Builder interface for configuring Whatsapp Cloud API services.
/// </summary>
public interface IWhatsappCloudApiBuilder
{
    /// <summary>
    /// Adds and configures WhatsApp options to the service collection.
    /// </summary>
    /// <param name="configureWhatsappOption">Action to configure WhatsApp options.</param>
    /// <returns>The builder instance for chaining.</returns>
    IWhatsappCloudApiBuilder AddOptions(Action<WhatsappOptions> configureWhatsappOption);
    

    /// <summary>
    /// Adds a custom messaging service with a specified URL helper to the service collection.
    /// </summary>
    /// <typeparam name="TMessageUrlHelper">The type of the message URL helper.</typeparam>
    /// <returns>The builder instance for chaining.</returns>
    IWhatsappCloudApiBuilder AddMessagingService<TMessageUrlHelper>()
        where TMessageUrlHelper : class, IMessageServiceUrlHelper;

    /// <summary>
    /// Adds a custom media service with a specified URL helper to the service collection.
    /// </summary>
    /// <typeparam name="TMediaUrlHelper">The type of the media URL helper.</typeparam>
    /// <returns>The builder instance for chaining.</returns>
    IWhatsappCloudApiBuilder AddMediaService<TMediaUrlHelper>()
        where TMediaUrlHelper : class, IMediaServiceUrlHelper;
}