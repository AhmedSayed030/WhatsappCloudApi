namespace WhatsappCloudApi.Result.Models;

/// <summary>
/// Represents the result of a WhatsApp Cloud API media retrieval operation.
/// Contains information about a media file such as its URL, MIME type, hash, size, and ID.
/// </summary>
public class RetrieveMediaResult : ISuccessResult
{
    /// <summary>
    /// Gets or sets the URL where the media can be accessed.
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the MIME type of the media file.
    /// </summary>
    [JsonPropertyName("mime_type")]
    public string MimeType { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the SHA-256 hash of the media file for verification purposes.
    /// </summary>
    [JsonPropertyName("sha256")]
    public string Sha256 { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the size of the media file in bytes.
    /// </summary>
    [JsonPropertyName("file_size")]
    public long FileSize { get; set; }
    
    /// <summary>
    /// Gets or sets the unique identifier of the media file.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;
}