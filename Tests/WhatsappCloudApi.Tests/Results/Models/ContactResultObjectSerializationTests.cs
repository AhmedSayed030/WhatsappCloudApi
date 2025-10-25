using System.Text.Json;
using FluentAssertions;
using FluentAssertions.Json;
using Newtonsoft.Json.Linq;
using WhatsappCloudApi.Result.Models.Objects;

namespace WhatsappCloudApi.Tests.Results.Models;

public class ContactResultObjectSerializationTests
{
    [Fact]
    public void Deserialize_ContactResultObject_ShouldCreateValidObject()
    {
        // Arrange
        var jsonString = @"{
                ""wa_id"": ""123456789"",
                ""input"": ""+123456789""
            }";

        // Act
        var result = JsonSerializer.Deserialize<ContactResultObject>(jsonString);

        // Assert
        result.Should().NotBeNull();
        result.WaId.Should().Be("123456789");
        result.Input.Should().Be("+123456789");
    }

    [Fact]
    public void Serialize_ContactResultObject_ShouldCreateValidJson()
    {
        // Arrange
        var contactResultObject = new ContactResultObject
        {
            WaId = "123456789",
            Input = "+123456789"
        };

        // Act
        var jsonString = JsonSerializer.Serialize(contactResultObject);

        // Assert
        var expectedJson = JToken.Parse(@"{
                ""wa_id"": ""123456789"",
                ""input"": ""+123456789""
            }");

        var actualJson = JToken.Parse(jsonString);
        actualJson.Should().BeEquivalentTo(expectedJson);
    }
}