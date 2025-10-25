using Microsoft.Extensions.Options;
using WhatsappCloudApi.Meta.Helpers;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.Meta.DependencyInjection.Helpers;

/// <summary>
/// Dependency injection helper for the Whatsapp Cloud API message service URL.
/// This class extends the base MessageServiceUrlHelper to work with the .NET dependency injection system.
/// </summary>
public class DependencyMessageServiceUrlHelper : MessageServiceUrlHelper
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DependencyMessageServiceUrlHelper"/> class.
    /// </summary>
    /// <param name="options">The snapshot of WhatsappOptions injected from the DI container.</param>
    public DependencyMessageServiceUrlHelper(IOptionsSnapshot<WhatsappOptions> options) 
        : base(options.Value)
    {
    }
}