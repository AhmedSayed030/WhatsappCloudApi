using Microsoft.Extensions.Options;
using WhatsappCloudApi.Meta.Helpers;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.Meta.DependencyInjection.Helpers;

/// <summary>
/// Dependency injection implementation of the MediaServiceUrlHelper.
/// Provides functionality for handling media service URLs in a dependency injection context.
/// </summary>
public class DependencyMediaServiceUrlHelper : MediaServiceUrlHelper
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DependencyMediaServiceUrlHelper"/> class.
    /// </summary>
    /// <param name="options">The options snapshot containing WhatsApp configuration settings.</param>
    public DependencyMediaServiceUrlHelper(IOptionsSnapshot<WhatsappOptions> options) 
        : base(options.Value)
    {
    }
}