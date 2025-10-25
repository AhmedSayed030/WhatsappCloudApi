namespace WhatsappCloudApi.Services.Contracts;

/// <summary>
/// Provides functionality for interacting with WhatsApp messages.
/// This interface handles message operations such as sending messages and marking them as read.
/// </summary>
public interface IWhatsappMessageService : IWhatsappServiceBase
{
    /// <summary>
    /// Sends a WhatsApp message.
    /// </summary>
    /// <param name="message">The message to be sent.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains either a 
    /// <see cref="SuccessWhatsappServiceResult{MessageResult}"/> or a <see cref="FailureWhatsappServiceResult"/>.</returns>
    Task<IWhatsappServiceResult> SendMessage(Message message);
    
    /// <summary>
    /// Marks a WhatsApp message as read.
    /// </summary>
    /// <param name="messageId">The ID of the message to mark as read.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains either a 
    /// <see cref="SuccessWhatsappServiceResult"/> or a <see cref="FailureWhatsappServiceResult"/>.</returns>
    Task<IWhatsappServiceResult> MarkMessageAsRead(string messageId);
}