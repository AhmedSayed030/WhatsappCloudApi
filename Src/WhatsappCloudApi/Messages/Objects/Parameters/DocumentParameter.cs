using WhatsappCloudApi.JsonConverters.Factors;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Messages.Objects.Parameters;

/// <summary>
/// Represents a document parameter for WhatsApp Cloud API messages.
/// This class handles document-based messages with associated metadata.
/// </summary>
public class DocumentParameter() : ParameterBase<ParameterType>(ParameterType.Document), IHeaderParameter
{
    /// <summary>
    /// Gets or initializes the document object containing file details and reference information.
    /// </summary>
    [JsonConverter(typeof(MediaObjectBaseConverterFactory))]
    [JsonPropertyName("document")]
    public DocumentObject Document { get; init; } = new();
    
    /// <summary>
    /// Initializes a new instance of the <see cref="DocumentParameter"/> class with specified document properties.
    /// </summary>
    /// <param name="fileName">The name of the document file.</param>
    /// <param name="caption">The caption text for the document.</param>
    /// <param name="mediaReferenceType">The type of media reference.</param>
    /// <param name="key">The key identifying the document.</param>
    public DocumentParameter(string fileName, string caption, MediaReferenceType mediaReferenceType, string key) : this()
    {
        Document.Filename = fileName;
        Document.Caption = caption;
        Document.Reference.Type = mediaReferenceType;
        Document.Reference.Key = key;
    }
}