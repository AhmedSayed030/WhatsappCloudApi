using WhatsappCloudApi.JsonConverters;

namespace WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

/// <summary>
/// Represents a header parameter for WhatsApp Cloud API messages.
/// This interface is used as a marker for message header parameters.
/// </summary>
/// <remarks>
/// Implementations of this interface will be serialized/deserialized using the <see cref="HeaderParameterConverter"/>.
/// </remarks>
[JsonConverter(typeof(HeaderParameterConverter))]
public interface IHeaderParameter;