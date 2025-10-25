namespace WhatsappCloudApi.Extensions.Helpers.Contracts;

/// <summary>
/// Provides helper methods to generate URLs for WhatsApp Cloud API message-related operations.
/// </summary>
public interface IMessageServiceUrlHelper
{
    /// <summary>
    /// Gets the URL used for sending messages through the WhatsApp Cloud API.
    /// </summary>
    /// <returns>A string representing the complete URL for the send message endpoint.</returns>
    string GetSendMessageUrl();
    
    /// <summary>
    /// Gets the URL used for marking messages as read through the WhatsApp Cloud API.
    /// </summary>
    /// <returns>A string representing the complete URL for the mark as read endpoint.</returns>
    string GetMarkAsReadUrl();
}