using System.Net.Http.Json;
using WhatsappCloudApi.Extensions.Helpers.Contracts;

namespace WhatsappCloudApi.Services;

/// <summary>
/// Service for sending and managing WhatsApp messages through the WhatsApp Cloud API.
/// </summary>
public class WhatsappMessageService : WhatsappServiceBase, IWhatsappMessageService
{
    private readonly IMessageServiceUrlHelper _createUrlHelper;
        
    /// <summary>
    /// Initializes a new instance of the <see cref="WhatsappMessageService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to make API requests.</param>
    /// <param name="messageServiceUrlHelper">Helper to construct message service URLs.</param>
    /// <param name="options">WhatsApp API configuration options.</param>
    public WhatsappMessageService(HttpClient httpClient,
        IMessageServiceUrlHelper messageServiceUrlHelper,
        WhatsappOptions options) 
        : base(httpClient, options)
    {
        _createUrlHelper = messageServiceUrlHelper;
    }

    /// <summary>
    /// Sends a WhatsApp message through the Cloud API.
    /// </summary>
    /// <param name="message">The message to be sent.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains either a <see cref="SuccessWhatsappServiceResult{MessageResult}"/> 
    /// or a <see cref="FailureWhatsappServiceResult"/> depending on the API response.
    /// </returns>
    public async Task<IWhatsappServiceResult> SendMessage(Message message)
    {
        AddAuthHeader();
        var url = _createUrlHelper.GetSendMessageUrl();

        var content = JsonContent.Create(message);
        var response = await Client.PostAsync(url, content);
        
        return await response.DeserializeMessageResultResponseAsync();
    }
    
    /// <summary>
    /// Marks a WhatsApp message as read through the Cloud API.
    /// </summary>
    /// <param name="messageId">The ID of the message to mark as read.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains either a <see cref="SuccessWhatsappServiceResult"/>
    /// or a <see cref="FailureWhatsappServiceResult"/> depending on the API response.
    /// </returns>
    public async Task<IWhatsappServiceResult> MarkMessageAsRead(string messageId)
    {
        AddAuthHeader();
        var url = _createUrlHelper.GetMarkAsReadUrl();
        
        var markAsReadObject = MarkMessageAsReadObject.Create(messageId);
        var content = JsonContent.Create(markAsReadObject);
        var response = await Client.PostAsync(url, content);
        
        return await response.DeserializeResponseAsync();
    }
}