using System.Text.Json;
using FluentAssertions;
using Newtonsoft.Json.Linq;
using WhatsappCloudApi.JsonConverters;
using WhatsappCloudApi.Result;
using WhatsappCloudApi.Result.Models;
using WhatsappCloudApi.Result.Models.Contracts;
using WhatsappCloudApi.Result.Models.Objects;

namespace WhatsappCloudApi.Tests.JsonConverters;

public class ResultConverterTests
{
    private class TestSuccessResult : ISuccessResult
    {
        public string Id { get; set; } = null!;
        public string Status { get; set; } = null!;
    }

    private JsonSerializerOptions GetJsonOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
    }

    private JToken ParseJson(string json)
    {
        return JToken.Parse(json);
    }

    #region ResultConverter<TErrorResultModel> Tests

    [Fact]
    public void Read_WithSuccessResponse_ReturnsSuccessResult()
    {
        // Arrange
        var json = "{}";
        var options = GetJsonOptions();
        options.Converters.Add(new ResultConverter());

        // Act
        var result = JsonSerializer.Deserialize<IWhatsappServiceResult>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Should().BeOfType<SuccessWhatsappServiceResult>();
    }

    [Fact]
    public void Read_WithErrorResponse_ReturnsFailureResult()
    {
        // Arrange
        var json = @"{""error"":{""message"":""Invalid parameter"",""code"":100}}";
        var options = GetJsonOptions();
        options.Converters.Add(new ResultConverter());

        // Act
        var result = JsonSerializer.Deserialize<IWhatsappServiceResult>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Should().BeOfType<FailureWhatsappServiceResult>();

        var errorResult = (result as FailureWhatsappServiceResult)!;
        errorResult.ErrorDetails.Should().NotBeNull();
        errorResult.ErrorDetails.Error.Message.Should().Be("Invalid parameter");
        errorResult.ErrorDetails.Error.Code.Should().Be(100);
    }

    [Fact]
    public void Write_WithSuccessResult_SerializesCorrectly()
    {
        // Arrange
        var successResult = SuccessWhatsappServiceResult.Success();
        var options = GetJsonOptions();
        options.Converters.Add(new ResultConverter());

        // Act
        var json = JsonSerializer.Serialize(successResult, options);

        // Assert
        var expectedJson = @"{""isSuccess"":true}";
        ParseJson(json).Should().BeEquivalentTo(ParseJson(expectedJson));
    }

    [Fact]
    public void Write_WithFailureResult_SerializesErrorCorrectly()
    {
        // Arrange
        var errorObj = new ErrorResult
        {
            Error = new ErrorObject
            {
                Message = "Invalid parameter",
                Code = 100,
                Type = "Bad Request",
                ErrorData = new ErrorDataObject
                {
                    MessagingProduct = "whatsapp",
                    Details = "The request was invalid"
                },
                FbtraceId = "trace-123456",
                ErrorSubcode = 123,
            }
        };

        var failureResult = FailureWhatsappServiceResult.Failure(errorObj);
        var options = GetJsonOptions();
        options.Converters.Add(new ResultConverter());

        // Act
        var json = JsonSerializer.Serialize<IWhatsappServiceResult>(failureResult, options);

        // Assert
        var expectedJson = @"{
            ""error"": {
                ""message"": ""Invalid parameter"",
                ""code"": 100,
                ""type"": ""Bad Request"",
                ""error_data"": {
                    ""messaging_product"": ""whatsapp"",
                    ""details"": ""The request was invalid""
                },
                ""fbtrace_id"": ""trace-123456"",
                ""error_subcode"": 123
            }
        }";
        ParseJson(json).Should().BeEquivalentTo(ParseJson(expectedJson));
    }

    #endregion

    #region ResultConverter<TSuccessResultModel, TErrorResultModel> Tests

    [Fact]
    public void Read_WithSuccessData_ReturnsSuccessResultWithData()
    {
        // Arrange
        var json = @"{""id"":""msg123"",""status"":""sent""}";
        var options = GetJsonOptions();
        options.Converters.Add(new ResultConverter<TestSuccessResult>());

        // Assert
        var result = JsonSerializer.Deserialize<IWhatsappServiceResult>(json, options);

        var successResult = (result as SuccessWhatsappServiceResult<TestSuccessResult>)!;
        successResult.Data.Should().NotBeNull();
        successResult.Data.Id.Should().Be("msg123");
        successResult.Data.Status.Should().Be("sent");
    }

    [Fact]
    public void Read_WithErrorData_ReturnsFailureResult()
    {
        // Arrange
        var json = @"{""error"":{""message"":""Rate limit exceeded"",""code"":429}}";
        var options = GetJsonOptions();
        options.Converters.Add(new ResultConverter<TestSuccessResult>());

        // Act
        var result = JsonSerializer.Deserialize<IWhatsappServiceResult>(json, options);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Should().BeOfType<FailureWhatsappServiceResult>();

        var errorResult = (result as FailureWhatsappServiceResult)!;
        errorResult.ErrorDetails.Should().NotBeNull();
        errorResult.ErrorDetails.Error.Message.Should().Be("Rate limit exceeded");
        errorResult.ErrorDetails.Error.Code.Should().Be(429);
    }

    [Fact]
    public void Write_WithSuccessResultAndData_SerializesDataCorrectly()
    {
        // Arrange
        var successData = new TestSuccessResult { Id = "msg123", Status = "sent" };
        var successResult = SuccessWhatsappServiceResult<TestSuccessResult>.Success(successData);
        var options = GetJsonOptions();
        options.Converters.Add(new ResultConverter<TestSuccessResult>());

        // Act
        var json = JsonSerializer.Serialize<IWhatsappServiceResult>(successResult, options);

        // Assert
        var expectedJson = @"{""id"":""msg123"",""status"":""sent""}";
        ParseJson(json).Should().BeEquivalentTo(ParseJson(expectedJson));
    }

    [Fact]
    public void Write_WithFailureResultAndData_SerializesErrorCorrectly()
    {
        // Arrange
        var errorObj = new ErrorResult
        {
            Error = new ErrorObject
            {
                Message = "Invalid auth",
                Code = 401,
                Type = "Unauthorized",
                ErrorData = new ErrorDataObject
                {
                    MessagingProduct = "whatsapp",
                    Details = "The authentication token is invalid"
                },
                FbtraceId = "trace-654321",
                ErrorSubcode = 456,
            }
        };
        var failureResult = FailureWhatsappServiceResult.Failure(errorObj);
        var options = GetJsonOptions();
        options.Converters.Add(new ResultConverter<TestSuccessResult>());

        // Act
        var json = JsonSerializer.Serialize<IWhatsappServiceResult>(failureResult, options);

        // Assert
        var expectedJson = @"{
            ""error"": {
                ""message"": ""Invalid auth"",
                ""code"": 401,
                ""type"": ""Unauthorized"",
                ""error_data"": {
                    ""messaging_product"": ""whatsapp"",
                    ""details"": ""The authentication token is invalid""
                },
                ""fbtrace_id"": ""trace-654321"",
                ""error_subcode"": 456
            }
        }";
        ParseJson(json).Should().BeEquivalentTo(ParseJson(expectedJson));
    }

    [Fact]
    public void Deserialize_WithInvalidJson_ThrowsException()
    {
        // Arrange
        var invalidJson = "{invalid-json}";
        var options = GetJsonOptions();
        options.Converters.Add(new ResultConverter());

        // Act & Assert
        FluentActions.Invoking(() => JsonSerializer.Deserialize<IWhatsappServiceResult>(invalidJson, options))
            .Should().Throw<JsonException>();
    }


    #endregion
}