using System.Text.Json;
using FluentAssertions;
using FluentAssertions.Json;
using Newtonsoft.Json.Linq;
using WhatsappCloudApi.Result.Models;
using WhatsappCloudApi.Result.Models.Objects;

namespace WhatsappCloudApi.Tests.Results.Models;

public class ErrorResultSerializationTests
{
    [Fact]
    public void Deserialize_ErrorResult_ShouldCreateValidObject()
    {
        // Arrange
        var jsonString = @"{
                ""error"": {
                    ""message"": ""Invalid API key"",
                    ""type"": ""OAuthException"",
                    ""code"": 190,
                    ""error_data"": {
                        ""messaging_product"": ""whatsapp"",
                        ""details"": ""Error details here""
                    },
                    ""error_subcode"": 460,
                    ""fbtrace_id"": ""XrVvABCDEF123456""
                }
            }";

        // Act
        var result = JsonSerializer.Deserialize<ErrorResult>(jsonString);

        // Assert
        result.Should().NotBeNull();
        result.Error.Should().NotBeNull();
        result.Error.Message.Should().Be("Invalid API key");
        result.Error.Type.Should().Be("OAuthException");
        result.Error.Code.Should().Be(190);
        result.Error.ErrorSubcode.Should().Be(460);
        result.Error.FbtraceId.Should().Be("XrVvABCDEF123456");
        result.Error.ErrorData.Should().NotBeNull();
        result.Error.ErrorData.MessagingProduct.Should().Be("whatsapp");
        result.Error.ErrorData.Details.Should().Be("Error details here");
    }

    [Fact]
    public void Serialize_ErrorResult_ShouldCreateValidJson()
    {
        // Arrange
        var errorResult = new ErrorResult
        {
            Error = new ErrorObject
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
            }
        };

        // Act
        var jsonString = JsonSerializer.Serialize(errorResult, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        // Assert
        var expectedJson = JToken.Parse(@"{
                ""error"": {
                    ""message"": ""Invalid API key"",
                    ""type"": ""OAuthException"",
                    ""code"": 190,
                    ""error_data"": {
                        ""messaging_product"": ""whatsapp"",
                        ""details"": ""Error details here""
                    },
                    ""error_subcode"": 460,
                    ""fbtrace_id"": ""XrVvABCDEF123456""
                }
            }");

        var actualJson = JToken.Parse(jsonString);
        actualJson.Should().BeEquivalentTo(expectedJson);
    }
}