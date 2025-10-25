/// <summary>
/// Contains builders for WhatsApp Cloud API message components.
/// </summary>
namespace WhatsappCloudApi.Builders.Message.TemplateMessage;

/// <summary>
/// Base class for component builders in WhatsApp Cloud API template messages.
/// </summary>
/// <typeparam name="T">The derived builder type implementing the fluent interface pattern.</typeparam>
/// <param name="templateMessageBuilder">The parent template message builder.</param>
public abstract class ComponentBuilderBase<T>(TemplateMessageBuilder templateMessageBuilder)
    where T : ComponentBuilderBase<T>
{
    /// <summary>
    /// Completes the configuration of this component and returns to the parent template message builder.
    /// </summary>
    /// <returns>The parent template message builder.</returns>
    public TemplateMessageBuilder Done()
    {
        return templateMessageBuilder;
    }
}