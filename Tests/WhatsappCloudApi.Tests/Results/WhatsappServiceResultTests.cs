using FluentAssertions;
using WhatsappCloudApi.Result;
using WhatsappCloudApi.Result.Models;
using WhatsappCloudApi.Result.Models.Objects;

namespace WhatsappCloudApi.Tests.Results;

public class WhatsappServiceResultTests
{
    [Fact]
    public void SuccessWhatsappServiceResult_WithoutData_CreatesSuccessResult()
    {
        // Act
        var result = SuccessWhatsappServiceResult.Success();

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void SuccessWhatsappServiceResult_WithData_CreatesSuccessResult()
    {
        // Arrange
        var messageResult = new MessageResult
        {
            MessagingProduct = "whatsapp",
            Contacts =
            {
                new ContactResultObject { WaId = "1234567890", Input = "+1234567890" }
            },
            Messages =
            {
                new MessageResultObject { Id = "message-id-123", MessageStatus = "sent" }
            }
        };

        // Act
        var result = SuccessWhatsappServiceResult<MessageResult>.Success(messageResult);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeSameAs(messageResult);
        result.Data.MessagingProduct.Should().Be("whatsapp");
        result.Data.Contacts[0].WaId.Should().Be("1234567890");
        result.Data.Messages[0].Id.Should().Be("message-id-123");
    }
    
    [Fact]
    public void SuccessWhatsappServiceResult_Base_HasIsSuccessValue()
    {
        // Act
        var result = SuccessWhatsappServiceResult.Success();

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void FailureWhatsappServiceResult_WithError_CreatesFailureResult()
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

        // Act
        var result = FailureWhatsappServiceResult.Failure(errorResult);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorDetails.Should().BeSameAs(errorResult);
        result.ErrorDetails.Error.Message.Should().Be("Invalid request");
        result.ErrorDetails.Error.Code.Should().Be(400);
        result.ErrorDetails.Error.ErrorData.MessagingProduct.Should().Be("whatsapp");
    }
}