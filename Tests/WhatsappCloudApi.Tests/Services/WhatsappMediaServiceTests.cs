using System.Net;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Moq;
using Moq.Protected;
using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Options;
using WhatsappCloudApi.Result;
using WhatsappCloudApi.Result.Models;
using WhatsappCloudApi.Result.Models.Objects;
using WhatsappCloudApi.Services;

namespace WhatsappCloudApi.Tests.Services;

public class WhatsappMediaServiceTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpHandler;
    private readonly HttpClient _httpClient;
    private readonly Mock<IMediaServiceUrlHelper> _mockCreateUrlHelper;
    private readonly WhatsappOptions _options;
    private readonly string _testPhoneId = "1234567890";
    private readonly string _testAccessToken = "test_token_12345";
    private readonly string _testApiVersion = "v16.0";

    public WhatsappMediaServiceTests()
    {
        _mockHttpHandler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
        _httpClient = new HttpClient(_mockHttpHandler.Object);
        _mockCreateUrlHelper = new Mock<IMediaServiceUrlHelper>();
            
        _options = new WhatsappOptions
        {
            PhoneId = _testPhoneId,
            AccessToken = _testAccessToken,
            ApiVersion = _testApiVersion
        };
    }

    [Fact]
    public async Task UploadMedia_WithValidStream_ReturnsSuccessResult()
    {
        // Arrange
        var expectedUrl = $"https://graph.facebook.com/{_testApiVersion}/{_testPhoneId}/media";
        _mockCreateUrlHelper
            .Setup(x => x.GetUploadMediaUrl())
            .Returns(expectedUrl);

        var mediaType = "image/jpeg";
        var mediaContent = new byte[] { 0x01, 0x02, 0x03, 0x04 };
        var mediaStream = new MemoryStream(mediaContent);

        var successResponse = new UploadMediaResult
        {
            Id = "123456789"
        };

        var jsonResponse = JsonSerializer.Serialize(successResponse);
            
        _mockHttpHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
            })
            .Callback<HttpRequestMessage, CancellationToken>((request, _) =>
            {
                // Verify the request
                request.Method.Should().Be(HttpMethod.Post);
                request.RequestUri!.ToString().Should().Be(expectedUrl);
                request.Headers.Authorization!.Scheme.Should().Be("Bearer");
                request.Headers.Authorization!.Parameter.Should().Be(_testAccessToken);
                    
                // Check if it's multipart form data
                request.Content.Should().BeOfType<MultipartFormDataContent>();
            });

        var service = new WhatsappMediaService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Act
        var result = await service.UploadMedia(mediaStream, mediaType);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Should().BeOfType<SuccessWhatsappServiceResult<UploadMediaResult>>();
            
        var successResult = result as SuccessWhatsappServiceResult<UploadMediaResult>;
        successResult!.Data.Should().NotBeNull();
        successResult.Data.Id.Should().Be("123456789");
            
        // Verify CreateUrlHelper was called correctly
        _mockCreateUrlHelper.Verify(x => x.GetUploadMediaUrl(), Times.Once);
    }

    [Fact]
    public async Task UploadMedia_WithInvalidMediaType_ReturnsFailureResult()
    {
        // Arrange
        var expectedUrl = $"https://graph.facebook.com/{_testApiVersion}/{_testPhoneId}/media";
        _mockCreateUrlHelper
            .Setup(x => x.GetUploadMediaUrl())
            .Returns(expectedUrl);

        var invalidMediaType = "invalid/type";
        var mediaContent = new byte[] { 0x01, 0x02, 0x03, 0x04 };
        var mediaStream = new MemoryStream(mediaContent);

        var errorResponse = new ErrorResult
        {
            Error = new ErrorObject
            {
                Message = "Invalid media type",
                Type = "OAuthException",
                Code = 100,
                ErrorData = new ErrorDataObject
                {
                    MessagingProduct = "whatsapp",
                    Details = "Unsupported media type"
                },
                FbtraceId = "XYZ123456789"
            }
        };

        var jsonResponse = JsonSerializer.Serialize(errorResponse);
            
        _mockHttpHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.BadRequest,
                Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
            });

        var service = new WhatsappMediaService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Act
        var result = await service.UploadMedia(mediaStream, invalidMediaType);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Should().BeOfType<FailureWhatsappServiceResult>();
            
        var failureResult = result as FailureWhatsappServiceResult;
        failureResult!.ErrorDetails.Should().NotBeNull();
        failureResult.ErrorDetails.Error.Message.Should().Be("Invalid media type");
    }

    [Fact]
    public async Task RetrieveMedia_WithValidMediaId_ReturnsSuccessResult()
    {
        // Arrange
        var mediaId = "123456789";
        var expectedUrl = $"https://graph.facebook.com/{_testApiVersion}/{mediaId}";
            
        _mockCreateUrlHelper
            .Setup(x => x.GetRetrieveMediaUrl(mediaId))
            .Returns(expectedUrl);

        var successResponse = new RetrieveMediaResult
        {
            Url = "https://example.com/media/123456789",
            MimeType = "image/jpeg",
            Sha256 = "abcdef123456",
            FileSize = 1024
        };

        var jsonResponse = JsonSerializer.Serialize(successResponse);
            
        _mockHttpHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
            })
            .Callback<HttpRequestMessage, CancellationToken>((request, _) =>
            {
                // Verify the request
                request.Method.Should().Be(HttpMethod.Get);
                request.RequestUri!.ToString().Should().Be(expectedUrl);
                request.Headers.Authorization!.Scheme.Should().Be("Bearer");
                request.Headers.Authorization!.Parameter.Should().Be(_testAccessToken);
            });

        var service = new WhatsappMediaService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Act
        var result = await service.RetrieveMedia(mediaId);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Should().BeOfType<SuccessWhatsappServiceResult<RetrieveMediaResult>>();
            
        var successResult = result as SuccessWhatsappServiceResult<RetrieveMediaResult>;
        successResult!.Data.Should().NotBeNull();
        successResult.Data.Url.Should().Be("https://example.com/media/123456789");
        successResult.Data.MimeType.Should().Be("image/jpeg");
            
        // Verify CreateUrlHelper was called correctly
        _mockCreateUrlHelper.Verify(x => x.GetRetrieveMediaUrl(mediaId), Times.Once);
    }

    [Fact]
    public async Task RetrieveMediaIncludePhoneId_WithValidMediaId_ReturnsSuccessResult()
    {
        // Arrange
        var mediaId = "123456789";
        var baseUrl = $"https://graph.facebook.com/{_testApiVersion}/{mediaId}";
        var expectedUrl = $"{baseUrl}?phone_number_id={_testPhoneId}";
            
        _mockCreateUrlHelper
            .Setup(x => x.GetRetrieveMediaWithPhoneIdUrl(mediaId))
            .Returns(expectedUrl);

        var successResponse = new RetrieveMediaResult
        {
            Url = "https://example.com/media/123456789",
            MimeType = "image/jpeg",
            Sha256 = "abcdef123456",
            FileSize = 1024
        };

        var jsonResponse = JsonSerializer.Serialize(successResponse);
            
        _mockHttpHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
            })
            .Callback<HttpRequestMessage, CancellationToken>((request, _) =>
            {
                // Verify the request includes phone ID in query string
                request.Method.Should().Be(HttpMethod.Get);
                request.RequestUri!.ToString().Should().Be(expectedUrl);
                request.RequestUri.Query.Should().Contain($"phone_number_id={_testPhoneId}");
                request.Headers.Authorization!.Scheme.Should().Be("Bearer");
                request.Headers.Authorization!.Parameter.Should().Be(_testAccessToken);
            });

        var service = new WhatsappMediaService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Act
        var result = await service.RetrieveMediaIncludePhoneId(mediaId);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Should().BeOfType<SuccessWhatsappServiceResult<RetrieveMediaResult>>();
        
        // Verify CreateUrlHelper was called correctly
        _mockCreateUrlHelper.Verify(x => x.GetRetrieveMediaWithPhoneIdUrl(mediaId), Times.Once);
    }

    [Fact]
    public async Task DownloadMedia_WithValidUrl_ReturnsSuccessResult()
    {
        // Arrange
        var downloadUrl = "https://example.com/media/123456789";
        var mediaContent = new byte[] { 0x01, 0x02, 0x03, 0x04 };
            
        _mockHttpHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new ByteArrayContent(mediaContent)
            })
            .Callback<HttpRequestMessage, CancellationToken>((request, _) =>
            {
                // Verify the download request
                request.Method.Should().Be(HttpMethod.Get);
                request.RequestUri!.ToString().Should().Be(downloadUrl);
                request.Headers.Authorization!.Scheme.Should().Be("Bearer");
                request.Headers.Authorization!.Parameter.Should().Be(_testAccessToken);
            });

        var service = new WhatsappMediaService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Act
        var result = await service.DownloadMedia(downloadUrl);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Should().BeOfType<SuccessWhatsappServiceResult<DownloadMediaResult>>();
            
        var successResult = result as SuccessWhatsappServiceResult<DownloadMediaResult>;
        successResult!.Data.Should().NotBeNull();
        successResult.Data.Stream.Should().NotBeNull();
            
        // Verify stream content
        using var ms = new MemoryStream();
        await successResult.Data.Stream.CopyToAsync(ms);
        ms.ToArray().Should().BeEquivalentTo(mediaContent);
    }

    [Fact]
    public async Task DownloadMedia_WithInvalidUrl_ThrowsException()
    {
        // Arrange
        var invalidUrl = "https://example.com/invalid/url";
            
        _mockHttpHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound,
                Content = new StringContent("Not Found")
            });

        var service = new WhatsappMediaService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Act & Assert
        await FluentActions.Invoking(async () => await service.DownloadMedia(invalidUrl))
            .Should().ThrowAsync<HttpRequestException>()
            .Where(ex => ex.StatusCode == HttpStatusCode.NotFound);
    }
}