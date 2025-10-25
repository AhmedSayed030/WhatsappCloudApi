using WhatsappCloudApi.Messages.Objects.Components;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Builders.Message.TemplateMessage;

/// <summary>
/// Builder class for constructing body components of WhatsApp Cloud API templates.
/// </summary>
public class BodyComponentBuilder : ComponentBuilderBase<BodyComponentBuilder>
{
    private readonly BodyComponent _component;

    /// <summary>
    /// Initializes a new instance of the <see cref="BodyComponentBuilder"/> class.
    /// </summary>
    /// <param name="templateMessageBuilder">The parent template message builder.</param>
    /// <param name="component">The body component being built.</param>
    private BodyComponentBuilder(TemplateMessageBuilder templateMessageBuilder, BodyComponent component)
        : base(templateMessageBuilder)
    {
        _component = component;
    }

    /// <summary>
    /// Creates a new instance of <see cref="BodyComponentBuilder"/>.
    /// </summary>
    /// <param name="templateMessageBuilder">The parent template message builder.</param>
    /// <param name="component">The body component to build.</param>
    /// <returns>A new <see cref="BodyComponentBuilder"/> instance.</returns>
    internal static BodyComponentBuilder Create(TemplateMessageBuilder templateMessageBuilder, BodyComponent component)
    {
        return new BodyComponentBuilder(templateMessageBuilder, component);
    }

    /// <summary>
    /// Adds a parameter to the body component.
    /// </summary>
    /// <param name="parameter">The body parameter to add.</param>
    /// <returns>This builder instance for method chaining.</returns>
    public BodyComponentBuilder AddParameter(IBodyParameter parameter)
    {
        _component.Parameters.Add(parameter);
        return this;
    }
}