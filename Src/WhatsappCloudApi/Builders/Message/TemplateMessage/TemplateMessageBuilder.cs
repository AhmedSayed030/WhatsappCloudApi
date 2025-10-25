using WhatsappCloudApi.Messages.Objects.Components;

namespace WhatsappCloudApi.Builders.Message.TemplateMessage;

/// <summary>
/// Builder class for creating template messages for WhatsApp Cloud API.
/// </summary>
/// <remarks>
/// Implements the builder pattern for fluent creation of template messages,
/// allowing configuration of template name, language, namespace and components.
/// </remarks>
public class TemplateMessageBuilder : MessageBuilderBase<TemplateMessageBuilder, Messages.TemplateMessage>
{
    /// <summary>
    /// Creates a new instance of the TemplateMessageBuilder.
    /// </summary>
    /// <returns>A new TemplateMessageBuilder instance.</returns>
    public static TemplateMessageBuilder Create()
    {
        return new TemplateMessageBuilder();
    }

    /// <summary>
    /// Sets the name of the template.
    /// </summary>
    /// <param name="name">The name of the template to use.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public TemplateMessageBuilder Name(string name)
    {
        Message.Template.Name = name;
        return this;
    }

    /// <summary>
    /// Sets the language code for the template.
    /// </summary>
    /// <param name="language">The language code (e.g., "en_US").</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public TemplateMessageBuilder Language(string language)
    {
        Message.Template.Language.Code = language;
        return this;
    }

    /// <summary>
    /// Sets the namespace for the template.
    /// </summary>
    /// <param name="namespaceValue">The namespace value for the template.</param>
    /// <returns>The current builder instance for method chaining.</returns>
    public TemplateMessageBuilder Namespace(string namespaceValue)
    {
        Message.Template.Namespace = namespaceValue;
        return this;
    }

    /// <summary>
    /// Gets or creates a header component for the template.
    /// </summary>
    /// <returns>A HeaderComponentBuilder to configure the header component.</returns>
    public HeaderComponentBuilder HeaderComponent()
    {
        var component = Message.Template.Components.Find(c => c.Type == ComponentType.Header);

        if (component is not null)
            return HeaderComponentBuilder.Create(this, (component as HeaderComponent)!);

        component = new HeaderComponent();
        Message.Template.Components.Add(component);

        return HeaderComponentBuilder.Create(this, (component as HeaderComponent)!);
    }

    /// <summary>
    /// Gets or creates a body component for the template.
    /// </summary>
    /// <returns>A BodyComponentBuilder to configure the body component.</returns>
    public BodyComponentBuilder BodyComponent()
    {
        var component = Message.Template.Components.Find(c => c.Type == ComponentType.Body);

        if (component is not null)
            return BodyComponentBuilder.Create(this, (component as BodyComponent)!);

        component = new BodyComponent();
        Message.Template.Components.Add(component);

        return BodyComponentBuilder.Create(this, (component as BodyComponent)!);
    }

    /// <summary>
    /// Adds a new button component to the template.
    /// </summary>
    /// <returns>A ButtonComponentBuilder to configure the button component.</returns>
    public ButtonComponentBuilder AddButtonComponent()
    {
        var component = new ButtonComponent();
        Message.Template.Components.Add(component);

        return ButtonComponentBuilder.Create(this, component);
    }
}