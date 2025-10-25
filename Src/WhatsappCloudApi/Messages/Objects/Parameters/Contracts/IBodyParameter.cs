using WhatsappCloudApi.JsonConverters;

namespace WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

/// <summary>
/// Interface representing a body parameter for WhatsApp Cloud API messages.
/// This interface is used as a marker for different types of body parameters
/// that can be included in message requests.
/// </summary>
/// <remarks>
/// Uses a custom JSON converter <see cref="BodyParameterConverter"/> to handle
/// serialization and deserialization of body parameters.
/// </remarks>
[JsonConverter(typeof(BodyParameterConverter))]
public interface IBodyParameter;