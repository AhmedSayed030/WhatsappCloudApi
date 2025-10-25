using WhatsappCloudApi.JsonConverters.Factors;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Messages.Objects.Parameters;

/// <summary>
/// Represents a parameter for sending image messages via the WhatsApp Cloud API.
/// </summary>
public class ImageParameter() : ParameterBase<ParameterType>(ParameterType.Image), IHeaderParameter
{
    /// <summary>
    /// Gets or initializes the image object containing image data and metadata.
    /// </summary>
    [JsonConverter(typeof(MediaObjectBaseConverterFactory))]
    [JsonPropertyName("image")]
    public ImageObject Image { get; init; } = new();
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ImageParameter"/> class with specified caption and media reference.
    /// </summary>
    /// <param name="caption">The caption for the image.</param>
    /// <param name="mediaReferenceType">The type of media reference (e.g. ID, URL).</param>
    /// <param name="key">The reference key for the image.</param>
    public ImageParameter(string caption, MediaReferenceType mediaReferenceType, string key) : this()
    {
        Image.Caption = caption;
        Image.Reference.Type = mediaReferenceType;
        Image.Reference.Key = key;
    }
}