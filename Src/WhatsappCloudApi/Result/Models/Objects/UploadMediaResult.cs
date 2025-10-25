namespace WhatsappCloudApi.Result.Models.Objects;

/// <summary>
/// Represents the result of a successful media upload operation in the WhatsApp Cloud API.
/// This class contains the unique identifier of the uploaded media file.
/// </summary>
public class UploadMediaResult : ISuccessResult
{
    /// <summary>
    /// Gets or sets the unique identifier of the uploaded media file.
    /// </summary>
    [JsonPropertyName("id")] 
    public string Id { get; set; } = null!;
}