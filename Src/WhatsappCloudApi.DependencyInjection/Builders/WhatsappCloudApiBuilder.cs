using Microsoft.Extensions.DependencyInjection;
using WhatsappCloudApi.DependencyInjection.Builders.Contracts;
using WhatsappCloudApi.DependencyInjection.Services;
using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Options;
using WhatsappCloudApi.Services.Contracts;

namespace WhatsappCloudApi.DependencyInjection.Builders;

/// <summary>
/// Internal builder class for configuring WhatsApp Cloud API services.
/// </summary>
internal class WhatsappCloudApiBuilder : IWhatsappCloudApiBuilder
{
    /// <summary>
    /// Gets the service collection to configure WhatsApp services.
    /// </summary>
    private IServiceCollection Services { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="WhatsappCloudApiBuilder"/> class.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    private WhatsappCloudApiBuilder(IServiceCollection services)
    {
        Services = services;
    }

    /// <summary>
    /// Creates a new instance of the <see cref="WhatsappCloudApiBuilder"/>.
    /// </summary>
    /// <param name="services">The service collection to configure.</param>
    /// <returns>A new instance of <see cref="IWhatsappCloudApiBuilder"/>.</returns>
    public static IWhatsappCloudApiBuilder Create(IServiceCollection services)
    {
        return new WhatsappCloudApiBuilder(services);
    }

    /// <summary>
    /// Adds and configures WhatsApp options to the service collection.
    /// </summary>
    /// <param name="configureWhatsappOption">Action to configure WhatsApp options.</param>
    /// <returns>The builder instance for method chaining.</returns>
    public IWhatsappCloudApiBuilder AddOptions(Action<WhatsappOptions> configureWhatsappOption)
    {
        Services.Configure(configureWhatsappOption);
        
        return this;
    }
    

    /// <summary>
    /// Adds WhatsApp messaging service with a custom URL helper implementation.
    /// </summary>
    /// <typeparam name="TMessageUrlHelper">Custom implementation of <see cref="IMessageServiceUrlHelper"/>.</typeparam>
    /// <returns>The builder instance for method chaining.</returns>
    public IWhatsappCloudApiBuilder AddMessagingService<TMessageUrlHelper>()
        where TMessageUrlHelper : class, IMessageServiceUrlHelper
    {
        Services.AddScoped<IWhatsappMessageService, DependencyWhatsappMessageService>()
            .AddScoped<IMessageServiceUrlHelper, TMessageUrlHelper>();

        return this;
    }

    /// <summary>
    /// Adds WhatsApp media service with a custom URL helper implementation.
    /// </summary>
    /// <typeparam name="TMediaUrlHelper">Custom implementation of <see cref="IMediaServiceUrlHelper"/>.</typeparam>
    /// <returns>The builder instance for method chaining.</returns>
    public IWhatsappCloudApiBuilder AddMediaService<TMediaUrlHelper>()
        where TMediaUrlHelper : class, IMediaServiceUrlHelper
    {
        Services.AddScoped<IWhatsappMediaService, DependencyWhatsappMediaService>()
            .AddScoped<IMediaServiceUrlHelper, TMediaUrlHelper>();

        return this;
    }
}