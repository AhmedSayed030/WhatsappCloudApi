using WhatsappCloudApi.Extensions.Helpers.Contracts;

namespace WhatsappCloudApi.Services;

public class WhatsappMediaService : WhatsappServiceBase, IWhatsappMediaService
{
    private readonly IMediaServiceUrlHelper _createUrlHelper;

    public WhatsappMediaService(HttpClient httpClient,
        IMediaServiceUrlHelper mediaServiceUrlHelper,
        WhatsappOptions options)
        : base(httpClient, options)
    {
        _createUrlHelper = mediaServiceUrlHelper;
    }

    public async Task<IWhatsappServiceResult> UploadMedia(Stream stream, string type)
    {
        AddAuthHeader();
        var url = _createUrlHelper.GetUploadMediaUrl();

        using var form = new MultipartFormDataContent();

        var streamContent = new StreamContent(stream);
        streamContent.Headers.ContentType = new MediaTypeHeaderValue(type);

        form.Add(streamContent, "file", "file." + type.Split('/')[1]);
        form.Add(new StringContent(type), "type");
        form.Add(new StringContent("whatsapp"), "messaging_product");

        var response = await Client.PostAsync(url, form);
        return await response.DeserializeUploadMediaResultResponseAsync();
    }

    public async Task<IWhatsappServiceResult> RetrieveMedia(string mediaId)
    {
        AddAuthHeader();
        var url = _createUrlHelper.GetRetrieveMediaUrl(mediaId);

        var response = await Client.GetAsync(url);
        return await response.DeserializeRetrieveMediaResultResponseAsync();
    }

    public async Task<IWhatsappServiceResult> RetrieveMediaIncludePhoneId(string mediaId)
    {
        AddAuthHeader();
        var url = _createUrlHelper.GetRetrieveMediaWithPhoneIdUrl(mediaId);

        var response = await Client.GetAsync(url);
        return await response.DeserializeRetrieveMediaResultResponseAsync();
    }

    public async Task<IWhatsappServiceResult> DownloadMedia(string url)
    {
        AddAuthHeader();

        var response = await Client.GetAsync(url, HttpCompletionOption.ResponseContentRead);

        response.EnsureSuccessStatusCode();

        return await response.DeserializeDownloadMediaResultResponseAsync();
    }
}