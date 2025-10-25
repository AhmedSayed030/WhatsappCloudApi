namespace WhatsappCloudApi.Messages.Objects.Parameters;

/// <summary>
/// Base abstract class for parameters that require a type property.
/// </summary>
/// <typeparam name="TType">The enum type that defines acceptable parameter types.</typeparam>
public abstract class ParameterBase<TType>
    where TType : Enum
{
    /// <summary>
    /// Gets or initializes the type of the parameter.
    /// This property is serialized as "type" in JSON output.
    /// </summary>
    [JsonPropertyName("type")]
    public TType Type { get; init; } = default!;

    /// <summary>
    /// Initializes a new instance of the <see cref="ParameterBase{TType}"/> class.
    /// </summary>
    protected ParameterBase()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ParameterBase{TType}"/> class with a specified type.
    /// </summary>
    /// <param name="type">The type of the parameter.</param>
    protected ParameterBase(TType type)
    {
        Type = type;
    }
}