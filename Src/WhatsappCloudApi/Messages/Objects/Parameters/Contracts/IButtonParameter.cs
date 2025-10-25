using WhatsappCloudApi.JsonConverters;

namespace WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

/// <summary>
/// Interface for Whatsapp button parameters.
/// Represents the base contract for different types of button parameters
/// that can be used in Whatsapp message templates.
/// </summary>
/// <remarks>
/// This interface is used with a custom JSON converter <see cref="ButtonParameterConverter"/>
/// to properly serialize and deserialize button parameters.
/// </remarks>
 [JsonConverter(typeof(ButtonParameterConverter))]
public interface IButtonParameter;