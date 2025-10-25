using WhatsappCloudApi.Result.Models;

namespace WhatsappCloudApi.JsonConverters;

/// <summary>
/// Generic JSON converter for handling WhatsApp service results with specific success model types.
/// Converts between JSON and IWhatsappServiceResult objects with typed success data.
/// </summary>
/// <typeparam name="TSuccessResultModel">The type of successful result model.</typeparam>
public class ResultConverter<TSuccessResultModel> : JsonConverter<IWhatsappServiceResult>
    where TSuccessResultModel : class, ISuccessResult
{
    /// <summary>
    /// Reads and converts JSON to an IWhatsappServiceResult object with typed success data.
    /// </summary>
    /// <param name="reader">The Utf8JsonReader to read from.</param>
    /// <param name="typeToConvert">The type to convert.</param>
    /// <param name="options">The JsonSerializerOptions to use.</param>
    /// <returns>An IWhatsappServiceResult that represents either a success with typed data or failure.</returns>
    /// <exception cref="JsonException">Thrown when deserialization fails.</exception>
    public override IWhatsappServiceResult Read(ref Utf8JsonReader reader, Type typeToConvert,
        JsonSerializerOptions options)
    {
        // Parse the JSON document
        using var document = JsonDocument.ParseValue(ref reader);
        var rootElement = document.RootElement;

        // Check for "error" property
        if (rootElement.TryGetProperty("error", out _))
        {
            // Deserialize the error object
            var error = rootElement.Deserialize<ErrorResult>(options)
                        ?? throw new JsonException("Failed to deserialize error data");

            // Return a failure result
            return FailureWhatsappServiceResult.Failure(error);
        }

        // Deserialize the success object
        var success = rootElement.Deserialize<TSuccessResultModel>(options)
                      ?? throw new JsonException("Failed to deserialize success data");

        // Return a success result
        return SuccessWhatsappServiceResult<TSuccessResultModel>.Success(success);
    }

    /// <summary>
    /// Writes an IWhatsappServiceResult object with typed success data to JSON.
    /// </summary>
    /// <param name="writer">The Utf8JsonWriter to write to.</param>
    /// <param name="value">The IWhatsappServiceResult to convert to JSON.</param>
    /// <param name="options">The JsonSerializerOptions to use.</param>
    public override void Write(Utf8JsonWriter writer, IWhatsappServiceResult value, JsonSerializerOptions options)
    {
        // Check if the result is successful
        if (value.IsSuccess)
        {
            // Serialize success result
            var successResult = (SuccessWhatsappServiceResult<TSuccessResultModel>)value;
            JsonSerializer.Serialize(writer, successResult.Data, options);
        }
        else
        {
            // Serialize error result
            var errorResult = (FailureWhatsappServiceResult)value;
            JsonSerializer.Serialize(writer, errorResult.ErrorDetails, options);
        }
    }
}



/// <summary>
/// Namespace containing JSON converters for WhatsappCloudApi.
/// </summary>
/// <summary>
/// JSON converter for handling WhatsApp service results.
/// Converts between JSON and IWhatsappServiceResult objects.
/// </summary>
public class ResultConverter : JsonConverter<IWhatsappServiceResult> 
{
    /// <summary>
    /// Reads and converts JSON to an IWhatsappServiceResult object.
    /// </summary>
    /// <param name="reader">The Utf8JsonReader to read from.</param>
    /// <param name="typeToConvert">The type to convert.</param>
    /// <param name="options">The JsonSerializerOptions to use.</param>
    /// <returns>An IWhatsappServiceResult that represents either a success or failure.</returns>
    /// <exception cref="JsonException">Thrown when deserialization fails.</exception>
    public override IWhatsappServiceResult Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected StartObject token");
        
        using var doc = JsonDocument.ParseValue(ref reader);

        // Determine whether the JSON contains an "error" property
        if (!doc.RootElement.TryGetProperty("error", out _))
        {
            // No "error" property, return a success result
            return SuccessWhatsappServiceResult.Success();
        }

        // Deserialize the error object
        var error = doc.RootElement.Deserialize<ErrorResult>(options)
                    ?? throw new JsonException("Failed to deserialize error data");

        // Return a failure result with the deserialized error
        return FailureWhatsappServiceResult.Failure(error);
    }

    /// <summary>
    /// Writes an IWhatsappServiceResult object to JSON.
    /// </summary>
    /// <param name="writer">The Utf8JsonWriter to write to.</param>
    /// <param name="value">The IWhatsappServiceResult to convert to JSON.</param>
    /// <param name="options">The JsonSerializerOptions to use.</param>
    public override void Write(Utf8JsonWriter writer, IWhatsappServiceResult value, JsonSerializerOptions options)
    {
        // Check if the result is successful
        if (value.IsSuccess)
        {
            // Serialize success result
            JsonSerializer.Serialize(writer, (SuccessWhatsappServiceResult)value, options);
        }
        else
        {
            // Serialize error result
            var errorResult = (FailureWhatsappServiceResult)value;
            JsonSerializer.Serialize(writer, errorResult.ErrorDetails, options);
        }
    }
}