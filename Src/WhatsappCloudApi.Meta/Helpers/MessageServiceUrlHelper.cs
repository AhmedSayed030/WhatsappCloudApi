using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Meta.Constants;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.Meta.Helpers;

/// <summary>
/// Helper class for generating WhatsApp Cloud API service URLs.
/// </summary>
public class MessageServiceUrlHelper : IMessageServiceUrlHelper
{
    private readonly WhatsappOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="MessageServiceUrlHelper"/> class.
    /// </summary>
    /// <param name="options">The WhatsApp configuration options containing API version and phone ID.</param>
    public MessageServiceUrlHelper(WhatsappOptions options)
    {
        _options = options;
    }

    /// <summary>
    /// Generates the URL for sending messages via the WhatsApp Cloud API.
    /// </summary>
    /// <returns>A formatted URL string for the send message endpoint.</returns>
    public string GetSendMessageUrl()
    {
        return $"{WhatsappCloudApiConstants.BaseUrl}/{_options.ApiVersion}/{_options.PhoneId}/{WhatsappCloudApiConstants.SendMessageEndpoint}";
    }

    /// <summary>
    /// Generates the URL for marking messages as read via the WhatsApp Cloud API.
    /// </summary>
    /// <returns>A formatted URL string for the mark-as-read endpoint.</returns>
    public string GetMarkAsReadUrl()
    {
        return $"{WhatsappCloudApiConstants.BaseUrl}/{_options.ApiVersion}/{_options.PhoneId}/{WhatsappCloudApiConstants.MarkAsRead}";
    }
}