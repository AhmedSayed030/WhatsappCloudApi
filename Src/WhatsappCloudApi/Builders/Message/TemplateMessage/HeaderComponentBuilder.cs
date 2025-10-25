using WhatsappCloudApi.Messages.Objects.Components;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Builders.Message.TemplateMessage;

/// <summary>
/// Builder for header components in WhatsApp message templates.
/// </summary>
public class HeaderComponentBuilder : ComponentBuilderBase<HeaderComponentBuilder>
{
    private readonly HeaderComponent _component;

    /// <summary>
    /// Initializes a new instance of the <see cref="HeaderComponentBuilder"/> class.
    /// </summary>
    /// <param name="templateMessageBuilder">The parent template message builder.</param>
    /// <param name="component">The header component to build.</param>
    private HeaderComponentBuilder(TemplateMessageBuilder templateMessageBuilder, HeaderComponent component) 
        : base(templateMessageBuilder)
    {
        _component = component;
    }
    
    /// <summary>
    /// Creates a new instance of the <see cref="HeaderComponentBuilder"/> class.
    /// </summary>
    /// <param name="templateMessageBuilder">The parent template message builder.</param>
    /// <param name="component">The header component to build.</param>
    /// <returns>A new instance of <see cref="HeaderComponentBuilder"/>.</returns>
    internal static HeaderComponentBuilder Create(TemplateMessageBuilder templateMessageBuilder, HeaderComponent component)
    {
        return new HeaderComponentBuilder(templateMessageBuilder, component);
    }
    
    /// <summary>
    /// Adds a parameter to the header component.
    /// </summary>
    /// <param name="parameter">The parameter to add.</param>
    /// <returns>This builder instance for method chaining.</returns>
    public HeaderComponentBuilder AddParameter(IHeaderParameter parameter)
    {
        _component.Parameters.Add(parameter);
        return this;
    }
}