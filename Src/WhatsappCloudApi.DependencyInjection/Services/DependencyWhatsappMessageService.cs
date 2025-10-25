using Microsoft.Extensions.Options;
using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Options;
using WhatsappCloudApi.Services;

namespace WhatsappCloudApi.DependencyInjection.Services;

/// <summary>
/// Dependency injection implementation of WhatsappMessageService.
/// This class serves as a wrapper for the WhatsappMessageService that works with the dependency injection system.
/// </summary>
public class DependencyWhatsappMessageService : WhatsappMessageService
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DependencyWhatsappMessageService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used for making API requests.</param>
    /// <param name="createUrlHelper">Helper service for creating API endpoint URLs.</param>
    /// <param name="options">Configuration options for the Whatsapp Cloud API.</param>
    public DependencyWhatsappMessageService(HttpClient httpClient,
        IMessageServiceUrlHelper createUrlHelper,
        IOptionsSnapshot<WhatsappOptions> options) : base(httpClient, createUrlHelper, options.Value)
    {
    }
}