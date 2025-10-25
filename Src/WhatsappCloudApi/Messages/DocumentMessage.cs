using WhatsappCloudApi.JsonConverters.Factors;
using WhatsappCloudApi.Messages.Objects.Contracts;

namespace WhatsappCloudApi.Messages;

/// <summary>
/// Represents a document message that can be sent through the WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// This class inherits from the base Message class and implements the IMessageIncludesMedia interface,
/// allowing it to handle document file attachments in WhatsApp messages.
/// </remarks>
public class DocumentMessage() : Message(MessageType.Document) , IMessageIncludesMedia
{
    /// <summary>
    /// Gets or initializes the document object containing information about the document being sent.
    /// </summary>
    /// <value>
    /// An instance of DocumentObject representing the document file data.
    /// </value>
    [JsonConverter(typeof(MediaObjectBaseConverterFactory))]
    [JsonPropertyName("document")]
    public DocumentObject Document { get; init; } = new();
}