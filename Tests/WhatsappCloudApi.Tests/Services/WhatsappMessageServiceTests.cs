using System.Net;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Moq;
using Moq.Protected;
using WhatsappCloudApi.Builders.Message;
using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Options;
using WhatsappCloudApi.Result;
using WhatsappCloudApi.Result.Models;
using WhatsappCloudApi.Result.Models.Objects;
using WhatsappCloudApi.Services;

namespace WhatsappCloudApi.Tests.Services;

public class WhatsappMessageServiceTests
{
    private readonly Mock<HttpMessageHandler> _mockHttpHandler;
    private readonly HttpClient _httpClient;
    private readonly Mock<IMessageServiceUrlHelper> _mockCreateUrlHelper;
    private readonly WhatsappOptions _options;
    private readonly string _testPhoneId = "1234567890";
    private readonly string _testAccessToken = "test_token_12345";
    private readonly string _testApiVersion = "v16.0";

    public WhatsappMessageServiceTests()
    {
        _mockHttpHandler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
        _httpClient = new HttpClient(_mockHttpHandler.Object);
        _mockCreateUrlHelper = new Mock<IMessageServiceUrlHelper>();
            
        _options = new WhatsappOptions
        {
            PhoneId = _testPhoneId,
            AccessToken = _testAccessToken,
            ApiVersion = _testApiVersion
        };
    }

    [Fact]
    public async Task SendMessage_WithValidTextMessage_ReturnsSuccessResult()
    {
        // Arrange
        var expectedUrl = $"https://graph.facebook.com/{_testApiVersion}/{_testPhoneId}/messages";
        _mockCreateUrlHelper
            .Setup(x => x.GetSendMessageUrl())
            .Returns(expectedUrl);

        var successResponse = new MessageResult
        {
            MessagingProduct = "whatsapp",
            Contacts = { new ContactResultObject { WaId = "9876543210", Input = "+9876543210" } },
            Messages = { new MessageResultObject { Id = "wamid.123456789", MessageStatus = "sent" } }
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
                // Verify the request was sent correctly
                request.Method.Should().Be(HttpMethod.Post);
                request.RequestUri!.ToString().Should().Be(expectedUrl);
                request.Headers.Authorization!.Scheme.Should().Be("Bearer");
                request.Headers.Authorization!.Parameter.Should().Be(_testAccessToken);
            });

        var service = new WhatsappMessageService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Create a text message to send
        var textMessage = MessagesBuilder.CreateText()
            .To("9876543210")
            .Body("Hello, this is a test message.")
            .Build();

        // Act
        var result = await service.SendMessage(textMessage);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Should().BeOfType<SuccessWhatsappServiceResult<MessageResult>>();
            
        var successResult = result as SuccessWhatsappServiceResult<MessageResult>;
        successResult!.Data.Should().NotBeNull();
        successResult.Data.MessagingProduct.Should().Be("whatsapp");
        successResult.Data.Contacts.Should().HaveCount(1);
        successResult.Data.Contacts[0].WaId.Should().Be("9876543210");
        successResult.Data.Messages.Should().HaveCount(1);
        successResult.Data.Messages[0].Id.Should().Be("wamid.123456789");
        successResult.Data.Messages[0].MessageStatus.Should().Be("sent");
            
        // Verify CreateUrlHelper was called correctly
        _mockCreateUrlHelper.Verify(x => x.GetSendMessageUrl(), Times.Once);
    }

    [Fact]
    public async Task SendMessage_WithError_ReturnsFailureResult()
    {
        // Arrange
        var expectedUrl = $"https://graph.facebook.com/{_testApiVersion}/{_testPhoneId}/messages";
        _mockCreateUrlHelper
            .Setup(x => x.GetSendMessageUrl())
            .Returns(expectedUrl);

        var errorResponse = new ErrorResult
        {
            Error = new ErrorObject
            {
                Message = "Invalid WhatsApp ID",
                Type = "OAuthException",
                Code = 100,
                ErrorData = new ErrorDataObject
                {
                    MessagingProduct = "whatsapp",
                    Details = "Recipient phone number not in WhatsApp database"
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

        var service = new WhatsappMessageService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Create an invalid text message
        var textMessage = MessagesBuilder.CreateText()
            .To("invalid_number")
            .Body("Hello, this is a test message.")
            .Build();

        // Act
        var result = await service.SendMessage(textMessage);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Should().BeOfType<FailureWhatsappServiceResult>();
            
        var failureResult = result as FailureWhatsappServiceResult;
        failureResult!.ErrorDetails.Should().NotBeNull();
        failureResult.ErrorDetails.Error.Should().NotBeNull();
        failureResult.ErrorDetails.Error.Message.Should().Be("Invalid WhatsApp ID");
        failureResult.ErrorDetails.Error.Type.Should().Be("OAuthException");
        failureResult.ErrorDetails.Error.Code.Should().Be(100);
    }

    [Fact]
    public async Task SendMessage_WithTemplateMessage_ReturnsSuccessResult()
    {
        // Arrange
        var expectedUrl = $"https://graph.facebook.com/{_testApiVersion}/{_testPhoneId}/messages";
        _mockCreateUrlHelper
            .Setup(x => x.GetSendMessageUrl())
            .Returns(expectedUrl);

        var successResponse = new MessageResult
        {
            MessagingProduct = "whatsapp",
            Contacts = { new ContactResultObject { WaId = "9876543210", Input = "+9876543210" } },
            Messages = { new MessageResultObject { Id = "wamid.987654321", MessageStatus = "sent" } }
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
            });

        var service = new WhatsappMessageService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Create a template message
        var templateMessage = MessagesBuilder.CreateTemplate()
            .To("9876543210")
            .Name("sample_template")
            .Language("ar")
            .Build();

        // Act
        var result = await service.SendMessage(templateMessage);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Should().BeOfType<SuccessWhatsappServiceResult<MessageResult>>();
            
        var successResult = result as SuccessWhatsappServiceResult<MessageResult>;
        successResult!.Data.Should().NotBeNull();
        successResult.Data.MessagingProduct.Should().Be("whatsapp");
        successResult.Data.Messages[0].Id.Should().Be("wamid.987654321");
    }

    [Fact]
    public async Task MarkMessageAsRead_WithValidMessageId_ReturnsSuccessResult()
    {
        // Arrange
        var messageId = "wamid.123456789";
        var expectedUrl = $"https://graph.facebook.com/{_testApiVersion}/{_testPhoneId}/messages";
            
        _mockCreateUrlHelper
            .Setup(x => x.GetMarkAsReadUrl())
            .Returns(expectedUrl);
            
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
                Content = new StringContent("{\"success\": true}", Encoding.UTF8, "application/json")
            })
            .Callback<HttpRequestMessage, CancellationToken>((request, _) =>
            {
                // Verify the mark as read request
                request.Method.Should().Be(HttpMethod.Post);
                request.RequestUri!.ToString().Should().Be(expectedUrl);
                request.Headers.Authorization!.Scheme.Should().Be("Bearer");
                request.Headers.Authorization!.Parameter.Should().Be(_testAccessToken);
            });

        var service = new WhatsappMessageService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Act
        var result = await service.MarkMessageAsRead(messageId);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
            
        // Verify CreateUrlHelper was called correctly
        _mockCreateUrlHelper.Verify(x => x.GetMarkAsReadUrl(), Times.Once);
    }

    [Fact]
    public async Task MarkMessageAsRead_WithInvalidMessageId_ReturnsFailureResult()
    {
        // Arrange
        var invalidMessageId = "invalid_message_id";
        var expectedUrl = $"https://graph.facebook.com/{_testApiVersion}/{_testPhoneId}/messages";
            
        _mockCreateUrlHelper
            .Setup(x => x.GetMarkAsReadUrl())
            .Returns(expectedUrl);

        var errorResponse = new ErrorResult
        {
            Error = new ErrorObject
            {
                Message = "Invalid message ID",
                Type = "OAuthException",
                Code = 100,
                ErrorData = new ErrorDataObject
                {
                    MessagingProduct = "whatsapp",
                    Details = "Message ID does not exist"
                },
                FbtraceId = "ABC987654321"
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

        var service = new WhatsappMessageService(_httpClient, _mockCreateUrlHelper.Object, _options);

        // Act
        var result = await service.MarkMessageAsRead(invalidMessageId);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Should().BeOfType<FailureWhatsappServiceResult>();
            
        var failureResult = result as FailureWhatsappServiceResult;
        failureResult!.ErrorDetails.Should().NotBeNull();
        failureResult.ErrorDetails.Error.Message.Should().Be("Invalid message ID");
    }
}