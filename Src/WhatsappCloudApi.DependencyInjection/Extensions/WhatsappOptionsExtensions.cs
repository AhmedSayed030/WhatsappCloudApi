using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.DependencyInjection.Extensions;

/// <summary>
/// Provides extension methods for the WhatsappOptions class.
/// </summary>
public static class WhatsappOptionsExtensions
{
    /// <summary>
    /// Creates a new instance of WhatsappOptions with the same property values as the source.
    /// </summary>
    /// <param name="whatsappOptions">The WhatsappOptions instance to copy.</param>
    /// <returns>A new WhatsappOptions instance with copied values.</returns>
    public static WhatsappOptions Copy(this WhatsappOptions whatsappOptions)
    {
        return new WhatsappOptions
        {
            ApiVersion = whatsappOptions.ApiVersion,
            PhoneId = whatsappOptions.PhoneId,
            AccessToken = whatsappOptions.AccessToken
        };
    }
}