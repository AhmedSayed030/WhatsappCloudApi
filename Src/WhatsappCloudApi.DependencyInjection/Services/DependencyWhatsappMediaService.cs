using Microsoft.Extensions.Options;
using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Options;
using WhatsappCloudApi.Services;

namespace WhatsappCloudApi.DependencyInjection.Services;

/// <summary>
/// Provides a dependency-injected implementation of WhatsappMediaService.
/// This service handles media operations for the WhatsApp Cloud API while integrating with the dependency injection container.
/// </summary>
public class DependencyWhatsappMediaService : WhatsappMediaService
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DependencyWhatsappMediaService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to make requests to the WhatsApp Cloud API.</param>
    /// <param name="createUrlHelper">Helper service for creating media service URLs.</param>
    /// <param name="options">The WhatsApp configuration options accessed via IOptionsSnapshot.</param>
    public DependencyWhatsappMediaService(HttpClient httpClient,
        IMediaServiceUrlHelper createUrlHelper,
        IOptionsSnapshot<WhatsappOptions> options) : base(httpClient, createUrlHelper, options.Value)
    {
    }
}