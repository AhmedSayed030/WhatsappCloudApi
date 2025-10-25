namespace WhatsappCloudApi.JsonConverters
{
    /// <summary>
    /// JSON converter for Message objects that deserializes JSON into the appropriate Message-derived type
    /// based on the "type" property in the JSON.
    /// </summary>
    public class MessageJsonConverter : JsonConverter<Message>
    {
        /// <summary>
        /// Reads and converts JSON to a Message object by determining the appropriate concrete type.
        /// </summary>
        /// <param name="reader">The reader to read JSON from.</param>
        /// <param name="typeToConvert">The type of object to convert.</param>
        /// <param name="options">Options to control the behavior during deserialization.</param>
        /// <returns>A Message-derived object of the appropriate type based on the message type.</returns>
        /// <exception cref="JsonException">Thrown when the JSON is missing the type property or has an unsupported message type.</exception>
        public override Message? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.StartObject)
                throw new JsonException("Expected StartObject token");
        
            using var doc = JsonDocument.ParseValue(ref reader);
            var root = doc.RootElement;

            if (!root.TryGetProperty("type", out var typeProperty))
            {
                throw new JsonException("Missing 'type' property.");
            }

            var typeString = typeProperty.GetString();
            var type = Enum.TryParse<MessageType>(typeString!, true, out var messageType)
                ? messageType
                : throw new JsonException($"Unsupported message type: {typeString}");
        
        
            return type switch
            {
                MessageType.Audio => JsonSerializer.Deserialize<AudioMessage>(root.GetRawText(), options),
                MessageType.Document => JsonSerializer.Deserialize<DocumentMessage>(root.GetRawText(), options),
                MessageType.Image => JsonSerializer.Deserialize<ImageMessage>(root.GetRawText(), options),
                MessageType.Location => JsonSerializer.Deserialize<LocationMessage>(root.GetRawText(), options),
                MessageType.Reaction => JsonSerializer.Deserialize<ReactionMessage>(root.GetRawText(), options),
                MessageType.Sticker => JsonSerializer.Deserialize<StickerMessage>(root.GetRawText(), options),
                MessageType.Template => JsonSerializer.Deserialize<TemplateMessage>(root.GetRawText(), options),
                MessageType.Text => JsonSerializer.Deserialize<TextMessage>(root.GetRawText(), options),
                MessageType.Video => JsonSerializer.Deserialize<VideoMessage>(root.GetRawText(), options),
                MessageType.Contact => JsonSerializer.Deserialize<ContactMessage>(root.GetRawText(), options),
                MessageType.Interactive => JsonSerializer.Deserialize<InteractiveMessage>(root.GetRawText(), options),
                _ => throw new JsonException($"Unsupported message type: {type}")
            };
        }

        /// <summary>
        /// Writes a Message object to JSON using its concrete type for serialization.
        /// </summary>
        /// <param name="writer">The writer to write JSON to.</param>
        /// <param name="value">The Message object to write.</param>
        /// <param name="options">Options to control the behavior during serialization.</param>
        public override void Write(Utf8JsonWriter writer, Message value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }
}