namespace WhatsappCloudApi.Messages.Types;

/// <summary>
/// Represents the type of media reference that can be used in WhatsApp Cloud API.
/// </summary>
public enum MediaReferenceType
{
    /// <summary>
    /// Media is referenced by its ID, which was obtained from a previous upload to the WhatsApp servers.
    /// </summary>
    Id,
    
    /// <summary>
    /// Media is referenced by a URL link to an external resource.
    /// </summary>
    Link
}