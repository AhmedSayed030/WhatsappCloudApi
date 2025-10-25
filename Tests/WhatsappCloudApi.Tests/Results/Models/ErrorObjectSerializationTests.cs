using System.Text.Json;
using FluentAssertions;
using FluentAssertions.Json;
using Newtonsoft.Json.Linq;
using WhatsappCloudApi.Result.Models.Objects;

namespace WhatsappCloudApi.Tests.Results.Models;

public class ErrorObjectSerializationTests
{
    [Fact]
    public void Deserialize_ErrorObject_ShouldCreateValidObject()
    {
        // Arrange
        var jsonString = @"{
                ""message"": ""Invalid API key"",
                ""type"": ""OAuthException"",
                ""code"": 190,
                ""error_data"": {
                    ""messaging_product"": ""whatsapp"",
                    ""details"": ""Error details here""
                },
                ""error_subcode"": 460,
                ""fbtrace_id"": ""XrVvABCDEF123456""
            }";

        // Act
        var result = JsonSerializer.Deserialize<ErrorObject>(jsonString);

        // Assert
        result.Should().NotBeNull();
        result.Message.Should().Be("Invalid API key");
        result.Type.Should().Be("OAuthException");
        result.Code.Should().Be(190);
        result.ErrorSubcode.Should().Be(460);
        result.FbtraceId.Should().Be("XrVvABCDEF123456");
        result.ErrorData.Should().NotBeNull();
        result.ErrorData.MessagingProduct.Should().Be("whatsapp");
        result.ErrorData.Details.Should().Be("Error details here");
    }

    [Fact]
    public void Serialize_ErrorObject_ShouldCreateValidJson()
    {
        // Arrange
        var errorObject = new ErrorObject
        {
            Message = "Invalid API key",
            Type = "OAuthException",
            Code = 190,
            ErrorData = new ErrorDataObject
            {
                MessagingProduct = "whatsapp",
                Details = "Error details here"
            },
            ErrorSubcode = 460,
            FbtraceId = "XrVvABCDEF123456"
        };

        // Act
        var jsonString = JsonSerializer.Serialize(errorObject, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        // Assert
        var expectedJson = JToken.Parse(@"{
                ""message"": ""Invalid API key"",
                ""type"": ""OAuthException"",
                ""code"": 190,
                ""error_data"": {
                    ""messaging_product"": ""whatsapp"",
                    ""details"": ""Error details here""
                },
                ""error_subcode"": 460,
                ""fbtrace_id"": ""XrVvABCDEF123456""
            }");

        var actualJson = JToken.Parse(jsonString);
        actualJson.Should().BeEquivalentTo(expectedJson);
    }
}