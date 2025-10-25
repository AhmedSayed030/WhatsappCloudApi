namespace WhatsappCloudApi.Meta.Constants;

/// <summary>
/// Contains constant values used for WhatsApp Cloud API integration.
/// These constants represent URLs, endpoints, and other fixed values required for API communication.
/// </summary>
public static class WhatsappCloudApiConstants
{
    /// <summary>
    /// The base URL for the Meta Graph API.
    /// </summary>
    public const string BaseUrl = "https://graph.facebook.com";
    
    /// <summary>
    /// The endpoint for sending messages through the WhatsApp Cloud API.
    /// </summary>
    public const string SendMessageEndpoint = "messages";
    
    /// <summary>
    /// The endpoint for marking messages as read.
    /// </summary>
    public const string MarkAsRead = "messages";
    
    /// <summary>
    /// The endpoint for uploading media files.
    /// </summary>
    public const string UploadMedia = "media";
    
    /// <summary>
    /// The product identifier for WhatsApp messaging.
    /// </summary>
    public const string MessagingProduct  = "whatsapp";
}