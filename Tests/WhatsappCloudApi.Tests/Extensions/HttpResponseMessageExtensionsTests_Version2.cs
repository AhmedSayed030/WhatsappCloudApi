using System.Net;
using System.Text.Json;
using FluentAssertions;
using WhatsappCloudApi.Extensions;
using WhatsappCloudApi.Result;
using WhatsappCloudApi.Result.Models;
using WhatsappCloudApi.Result.Models.Objects;

namespace WhatsappCloudApi.Tests.Extensions;

public class HttpResponseExtensionsTests
{
    [Fact]
    public async Task DeserializeResponseAsync_WithSuccessResponse_ReturnsSuccessResult()
    {
        // Arrange
        var successResult = new UploadMediaResult
        {
            Id = "media-id-456"
        };

        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(JsonSerializer.Serialize(successResult))
        };

        // Act
        var result = await response.DeserializeResponseAsync();

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Should().BeOfType<SuccessWhatsappServiceResult>();
    }
    
    [Fact]
    public async Task DeserializeResponseAsync_WithErrorResponse_ReturnsFailureResult()
    {
        // Arrange
        var errorResult = new ErrorResult
        {
            Error = new ErrorObject
            {
                Message = "Invalid request",
                Type = "Bad Request",
                Code = 400,
                ErrorData = new ErrorDataObject
                {
                    MessagingProduct = "whatsapp",
                    Details = "The request was invalid"
                },
                FbtraceId = "trace-123456"
            }
        };

        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.BadRequest,
            Content = new StringContent(JsonSerializer.Serialize(errorResult))
        };

        // Act
        var result = await response.DeserializeResponseAsync();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Should().BeOfType<FailureWhatsappServiceResult>();
    }
    [Fact]
    public async Task DeserializeMessageResultResponseAsync_WithSuccessResponse_ReturnsSuccessResult()
    {
        // Arrange
        var messageResult = new MessageResult
        {
            MessagingProduct = "whatsapp",
            Contacts =
            {
                new ContactResultObject
                {
                    WaId = "1234567890", Input = "+1234567890"
                }
            },
            Messages =
            {
                new MessageResultObject
                {
                    Id = "message-id-123", MessageStatus = "sent"
                }
            }
        };

        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(JsonSerializer.Serialize(messageResult))
        };

        // Act
        var result = await response.DeserializeMessageResultResponseAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<SuccessWhatsappServiceResult<MessageResult>>();
        result.IsSuccess.Should().BeTrue();

        var successResult = result as SuccessWhatsappServiceResult<MessageResult>;
        successResult.Should().NotBeNull();
        successResult.Data.Should().NotBeNull();
        successResult.Data.MessagingProduct.Should().Be("whatsapp");
        successResult.Data.Contacts.Should().HaveCount(1);
        successResult.Data.Contacts[0].WaId.Should().Be("1234567890");
        successResult.Data.Messages.Should().HaveCount(1);
        successResult.Data.Messages[0].Id.Should().Be("message-id-123");
    }

    
    [Fact]
    public async Task DeserializeMessageResultResponseAsync_WithErrorResponse_ReturnsFailureResult()
    {
        // Arrange
        var errorResult = new ErrorResult
        {
            Error = new ErrorObject
            {
                Message = "Invalid request",
                Type = "Bad Request",
                Code = 400,
                ErrorData = new ErrorDataObject
                {
                    MessagingProduct = "whatsapp",
                    Details = "The request was invalid"
                },
                FbtraceId = "trace-123456"
            }
        };

        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.BadRequest,
            Content = new StringContent(JsonSerializer.Serialize(errorResult))
        };

        // Act
        var result = await response.DeserializeMessageResultResponseAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeOfType<FailureWhatsappServiceResult>();
        result.IsSuccess.Should().BeFalse();

        var failureResult = result as FailureWhatsappServiceResult;
        failureResult.Should().NotBeNull();
        failureResult.ErrorDetails.Should().NotBeNull();
        failureResult.ErrorDetails.Error.Message.Should().Be("Invalid request");
        failureResult.ErrorDetails.Error.Type.Should().Be("Bad Request");
        failureResult.ErrorDetails.Error.Code.Should().Be(400);
        failureResult.ErrorDetails.Error.ErrorData.MessagingProduct.Should().Be("whatsapp");
        failureResult.ErrorDetails.Error.FbtraceId.Should().Be("trace-123456");
    }

}