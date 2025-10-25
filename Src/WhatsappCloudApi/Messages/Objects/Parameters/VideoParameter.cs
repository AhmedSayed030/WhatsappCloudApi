using WhatsappCloudApi.JsonConverters.Factors;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Messages.Objects.Parameters;

/// <summary>
/// Represents a parameter for video messages in the WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="ParameterBase{ParameterType}"/> with the parameter type set to Video.
/// It also implements <see cref="IHeaderParameter"/> interface.
/// </remarks>
public class VideoParameter() : ParameterBase<ParameterType>(ParameterType.Video), IHeaderParameter
{
    /// <summary>
    /// Gets the video object containing media reference and caption information.
    /// </summary>
    [JsonConverter(typeof(MediaObjectBaseConverterFactory))]
    [JsonPropertyName("video")]
    public VideoObject Video { get; init; } = new();
    
    /// <summary>
    /// Initializes a new instance of the <see cref="VideoParameter"/> class with specified caption and media reference.
    /// </summary>
    /// <param name="caption">The caption text for the video.</param>
    /// <param name="mediaReferenceType">The type of media reference (ID, URL, etc.).</param>
    /// <param name="key">The key or identifier for the video media.</param>
    public VideoParameter(string caption, MediaReferenceType mediaReferenceType, string key) : this()
    {
        Video.Caption = caption;
        Video.Reference.Type = mediaReferenceType;
        Video.Reference.Key = key;
    }
}