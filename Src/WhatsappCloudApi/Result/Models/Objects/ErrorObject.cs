namespace WhatsappCloudApi.Result.Models.Objects;

/// <summary>
/// Represents an error object returned by the WhatsApp Cloud API.
/// Contains detailed information about an error that occurred during an API request.
/// </summary>
public class ErrorObject
{
    /// <summary>
    /// Gets or sets the error message describing what went wrong.
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the type or category of the error.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the numeric error code identifying the error.
    /// </summary>
    [JsonPropertyName("code")]
    public int Code { get; set; }
    
    /// <summary>
    /// Gets or sets additional error data providing more context about the error.
    /// </summary>
    [JsonPropertyName("error_data")]
    public ErrorDataObject ErrorData { get; set; } = null!;
    
    /// <summary>
    /// Gets or sets the error subcode that provides more specific error classification.
    /// </summary>
    [JsonPropertyName("error_subcode")]
    public int ErrorSubcode { get; set; }
    
    /// <summary>
    /// Gets or sets the Facebook trace ID which can be used for debugging with Facebook support.
    /// </summary>
    [JsonPropertyName("fbtrace_id")]
    public string FbtraceId { get; set; } = null!;
}