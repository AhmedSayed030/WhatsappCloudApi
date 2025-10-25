namespace WhatsappCloudApi.Result.Models;

/// <summary>
/// Represents an error response from the WhatsApp Cloud API.
/// This class encapsulates the error information returned by the API.
/// </summary>
public class ErrorResult
{
    /// <summary>
    /// Gets or sets the error object containing detailed information about the error.
    /// </summary>
    [JsonPropertyName("error")]
    public ErrorObject Error { get; set; } = null!;
}