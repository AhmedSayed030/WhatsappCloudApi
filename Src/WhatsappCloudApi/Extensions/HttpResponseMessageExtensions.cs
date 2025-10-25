using WhatsappCloudApi.JsonConverters;
using WhatsappCloudApi.Result.Models;

namespace WhatsappCloudApi.Extensions;

public static class HttpResponseMessageExtensions
{
    public static async Task<IWhatsappServiceResult> DeserializeResponseAsync(this HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions
        {
            Converters =
            {
                new ResultConverter()
            }
        };

        return JsonSerializer.Deserialize<IWhatsappServiceResult>(content, options)!;
    }

    public static async Task<IWhatsappServiceResult> DeserializeUploadMediaResultResponseAsync(
        this HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        
        var options = new JsonSerializerOptions
        {
            Converters =
            {
                new ResultConverter<UploadMediaResult>()
            }
        };

        return JsonSerializer.Deserialize<IWhatsappServiceResult>(content, options)!;
        
    }

    public static async Task<IWhatsappServiceResult> DeserializeRetrieveMediaResultResponseAsync(
        this HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions
        {
            Converters =
            {
                new ResultConverter<RetrieveMediaResult>()
            }
        };

        return JsonSerializer.Deserialize<IWhatsappServiceResult>(content, options)!;
    }

    public static async Task<IWhatsappServiceResult> DeserializeMessageResultResponseAsync(
        this HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        
        var options = new JsonSerializerOptions
        {
            Converters =
            {
                new ResultConverter<MessageResult>()
            }
        };

        return JsonSerializer.Deserialize<IWhatsappServiceResult>(content, options)!;
        
    }

    public static async Task<IWhatsappServiceResult> DeserializeDownloadMediaResultResponseAsync(
        this HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            var stream = await response.Content.ReadAsStreamAsync();
            return SuccessWhatsappServiceResult<DownloadMediaResult>.Success(new DownloadMediaResult
            {
                Stream = stream
            });
        }
        
        var content = await response.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions
        {
            Converters =
            {
                new ResultConverter()
            }
        };
        
        return JsonSerializer.Deserialize<IWhatsappServiceResult>(content, options)!;
    }
}