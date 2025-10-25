namespace WhatsappCloudApi.Services.Contracts;

public interface IWhatsappMediaService : IWhatsappServiceBase
{
    /// <summary>
    /// Uploads media to the WhatsApp Cloud API.
    /// </summary>
    /// <param name="stream">The stream containing the media content to upload.</param>
    /// <param name="type">The MIME type of the media being uploaded.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains either a <see cref="SuccessWhatsappServiceResult{UploadMediaResult}"/> or <see cref="FailureWhatsappServiceResult"/>.
    /// </returns>
    Task<IWhatsappServiceResult> UploadMedia(Stream stream, string type);

    /// <summary>
    /// Retrieves media information from the WhatsApp Cloud API.
    /// </summary>
    /// <param name="mediaId">The ID of the media to retrieve.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains either a <see cref="SuccessWhatsappServiceResult{RetrieveMediaResult}"/> or <see cref="FailureWhatsappServiceResult"/>.
    /// </returns>
    Task<IWhatsappServiceResult> RetrieveMedia(string mediaId);

    /// <summary>
    /// Downloads media content from the WhatsApp Cloud API.
    /// </summary>
    /// <param name="mediaId">The ID of the media to download.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains either a <see cref="SuccessWhatsappServiceResult{RetrieveMediaResult}"/> or <see cref="FailureWhatsappServiceResult"/>.
    /// </returns>
    Task<IWhatsappServiceResult> DownloadMedia(string mediaId);
}