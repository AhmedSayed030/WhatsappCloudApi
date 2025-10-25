using System.Text.Json;
using FluentAssertions;
using FluentAssertions.Json;
using Newtonsoft.Json.Linq;
using WhatsappCloudApi.Result.Models.Objects;

namespace WhatsappCloudApi.Tests.Results.Models;

public class ErrorDataObjectSerializationTests
{
    [Fact]
    public void Deserialize_ErrorDataObject_ShouldCreateValidObject()
    {
        // Arrange
        var jsonString = @"{
                ""messaging_product"": ""whatsapp"",
                ""details"": ""Error details here""
            }";

        // Act
        var result = JsonSerializer.Deserialize<ErrorDataObject>(jsonString);

        // Assert
        result.Should().NotBeNull();
        result.MessagingProduct.Should().Be("whatsapp");
        result.Details.Should().Be("Error details here");
    }

    [Fact]
    public void Serialize_ErrorDataObject_ShouldCreateValidJson()
    {
        // Arrange
        var errorDataObject = new ErrorDataObject
        {
            MessagingProduct = "whatsapp",
            Details = "Error details here"
        };

        // Act
        var jsonString = JsonSerializer.Serialize(errorDataObject, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        // Assert
        var expectedJson = JToken.Parse(@"{
                ""messaging_product"": ""whatsapp"",
                ""details"": ""Error details here""
            }");

        var actualJson = JToken.Parse(jsonString);
        actualJson.Should().BeEquivalentTo(expectedJson);
    }
}