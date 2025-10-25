using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Meta.Constants;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.Meta.Helpers;

/// <summary>
/// Helper class for generating WhatsApp Cloud API media service URLs.
/// </summary>
public class MediaServiceUrlHelper : IMediaServiceUrlHelper
{
    private readonly WhatsappOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="MediaServiceUrlHelper"/> class.
    /// </summary>
    /// <param name="options">The WhatsApp API configuration options.</param>
    public MediaServiceUrlHelper(WhatsappOptions options)
    {
        _options = options;
    }

    /// <summary>
    /// Generates the URL for uploading media to the WhatsApp Cloud API.
    /// </summary>
    /// <returns>The complete URL for media upload.</returns>
    public string GetUploadMediaUrl()
    {
        return $"{WhatsappCloudApiConstants.BaseUrl}/{_options.ApiVersion}/{_options.PhoneId}/{WhatsappCloudApiConstants.UploadMedia}";
    }

    /// <summary>
    /// Generates the URL for retrieving media from the WhatsApp Cloud API using the media ID.
    /// </summary>
    /// <param name="mediaId">The ID of the media to retrieve.</param>
    /// <returns>The complete URL for media retrieval.</returns>
    public string GetRetrieveMediaUrl(string mediaId)
    {
        return $"{WhatsappCloudApiConstants.BaseUrl}/{_options.ApiVersion}/{mediaId}";
    }

    /// <summary>
    /// Generates the URL for retrieving media from the WhatsApp Cloud API with phone ID included as a query parameter.
    /// </summary>
    /// <param name="mediaId">The ID of the media to retrieve.</param>
    /// <returns>The complete URL for media retrieval including the phone ID as a query parameter.</returns>
    public string GetRetrieveMediaWithPhoneIdUrl(string mediaId)
    {
        return $"{GetRetrieveMediaUrl(mediaId)}?phone_number_id={_options.PhoneId}";
    }
}