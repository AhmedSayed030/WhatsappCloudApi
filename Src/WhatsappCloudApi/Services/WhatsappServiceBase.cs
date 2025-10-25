namespace WhatsappCloudApi.Services;

/// <summary>
/// Base class for Whatsapp Cloud API services that provides common functionality.
/// </summary>
public abstract class WhatsappServiceBase : IWhatsappServiceBase
{
    /// <summary>
    /// Configuration options for Whatsapp Cloud API.
    /// </summary>
    protected readonly WhatsappOptions Options;
    
    /// <summary>
    /// HTTP client used for making requests to the Whatsapp Cloud API.
    /// </summary>
    protected readonly HttpClient Client;

    /// <summary>
    /// Initializes a new instance of the <see cref="WhatsappServiceBase"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client to use for API requests.</param>
    /// <param name="options">Configuration options for the Whatsapp Cloud API.</param>
    protected WhatsappServiceBase(HttpClient httpClient, WhatsappOptions options)
    {
        Options = options;
        Client = httpClient;
    }
    
    /// <summary>
    /// Adds the authorization header to the HTTP client if not already present.
    /// Uses the Bearer authentication scheme with the access token from the options.
    /// </summary>
    protected void AddAuthHeader()
    {
        if(Client.DefaultRequestHeaders.Authorization != null)
            return;
        
        Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Options.AccessToken);
    }
}