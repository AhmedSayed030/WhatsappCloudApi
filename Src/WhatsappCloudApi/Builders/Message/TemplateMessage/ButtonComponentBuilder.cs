using WhatsappCloudApi.Messages.Objects.Components;
using WhatsappCloudApi.Messages.Objects.Parameters.Contracts;

namespace WhatsappCloudApi.Builders.Message.TemplateMessage;

/// <summary>
/// Builder class for creating and configuring button components in WhatsApp templates.
/// Provides a fluent interface for setting button properties.
/// </summary>
public class ButtonComponentBuilder : ComponentBuilderBase<ButtonComponentBuilder>
{
    private readonly ButtonComponent _component;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="ButtonComponentBuilder"/> class.
    /// </summary>
    /// <param name="templateMessageBuilder">The parent template message builder.</param>
    /// <param name="component">The button component to configure.</param>
    private ButtonComponentBuilder(TemplateMessageBuilder templateMessageBuilder, ButtonComponent component) 
        : base(templateMessageBuilder)
    {
        _component = component;
    }
    
    /// <summary>
    /// Creates a new instance of the <see cref="ButtonComponentBuilder"/> class.
    /// </summary>
    /// <param name="templateMessageBuilder">The parent template message builder.</param>
    /// <param name="component">The button component to configure.</param>
    /// <returns>A new <see cref="ButtonComponentBuilder"/> instance.</returns>
    internal static ButtonComponentBuilder Create(TemplateMessageBuilder templateMessageBuilder, ButtonComponent component)
    {
        return new ButtonComponentBuilder(templateMessageBuilder, component);
    }

    /// <summary>
    /// Sets the sub-type of the button component.
    /// </summary>
    /// <param name="subType">The sub-type to set for the button.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public ButtonComponentBuilder SubType(ComponentSubType subType)
    {
        _component.SubType = subType;
        return this;
    }

    /// <summary>
    /// Sets the index position of the button component.
    /// </summary>
    /// <param name="index">The zero-based index position value.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public ButtonComponentBuilder Index(int index)
    {
        _component.Index = index;
        return this;
    }
    
    /// <summary>
    /// Adds a parameter to the button component.
    /// </summary>
    /// <param name="parameter">The button parameter to add.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public ButtonComponentBuilder AddParameter(IButtonParameter parameter)
    {
        _component.Parameters.Add(parameter);
        return this;
    }
}