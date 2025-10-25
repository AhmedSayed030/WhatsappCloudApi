namespace WhatsappCloudApi.Result;

/// <summary>
/// Interface defining the common behavior for all WhatsApp service operation results.
/// </summary>
public interface IWhatsappServiceResult
{
    /// <summary>
    /// Gets a value indicating whether the operation was successful.
    /// </summary>
    bool IsSuccess { get; }
}