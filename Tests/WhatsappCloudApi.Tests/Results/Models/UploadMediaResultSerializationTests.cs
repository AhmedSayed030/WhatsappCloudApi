using System.Text.Json;
using FluentAssertions;
using FluentAssertions.Json;
using Newtonsoft.Json.Linq;
using WhatsappCloudApi.Result.Models.Objects;

namespace WhatsappCloudApi.Tests.Results.Models;

public class UploadMediaResultSerializationTests
{
    [Fact]
    public void Deserialize_UploadMediaResult_ShouldCreateValidObject()
    {
        // Arrange
        var jsonString = @"{
                ""id"": ""123456789""
            }";

        // Act
        var result = JsonSerializer.Deserialize<UploadMediaResult>(jsonString);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be("123456789");
    }

    [Fact]
    public void Serialize_UploadMediaResult_ShouldCreateValidJson()
    {
        // Arrange
        var uploadMediaResult = new UploadMediaResult
        {
            Id = "123456789"
        };

        // Act
        var jsonString = JsonSerializer.Serialize(uploadMediaResult, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        // Assert
        var expectedJson = JToken.Parse(@"{
                ""id"": ""123456789""
            }");

        var actualJson = JToken.Parse(jsonString);
        actualJson.Should().BeEquivalentTo(expectedJson);
    }
}