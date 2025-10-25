namespace WhatsappCloudApi.Extensions.Helpers.Contracts;

/// <summary>
/// Provides helper methods for constructing URLs related to WhatsApp Cloud API media services.
/// </summary>
public interface IMediaServiceUrlHelper
{
    /// <summary>
    /// Gets the URL for uploading media to the WhatsApp Cloud API.
    /// </summary>
    /// <returns>A string containing the URL for media upload.</returns>
    string GetUploadMediaUrl();
    
    /// <summary>
    /// Gets the URL for retrieving media by ID.
    /// </summary>
    /// <param name="mediaId">The ID of the media to retrieve.</param>
    /// <returns>A string containing the URL for media retrieval.</returns>
    string GetRetrieveMediaUrl(string mediaId);
    
    /// <summary>
    /// Gets the URL for retrieving media by ID with phone ID context.
    /// </summary>
    /// <param name="mediaId">The ID of the media to retrieve.</param>
    /// <returns>A string containing the URL for media retrieval with phone ID.</returns>
    string GetRetrieveMediaWithPhoneIdUrl(string mediaId);
}