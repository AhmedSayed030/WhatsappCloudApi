using System.Text.Json;
using FluentAssertions;
using FluentAssertions.Json;
using Newtonsoft.Json.Linq;
using WhatsappCloudApi.Result.Models.Objects;

namespace WhatsappCloudApi.Tests.Results.Models;

public class MessageResultObjectSerializationTests
{
    [Fact]
    public void Deserialize_MessageResultObject_ShouldCreateValidObject()
    {
        // Arrange
        var jsonString = @"{
                ""id"": ""wamid.ABCabc123xyz"",
                ""message_status"": ""sent""
            }";

        // Act
        var result = JsonSerializer.Deserialize<MessageResultObject>(jsonString);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be("wamid.ABCabc123xyz");
        result.MessageStatus.Should().Be("sent");
    }

    [Fact]
    public void Serialize_MessageResultObject_ShouldCreateValidJson()
    {
        // Arrange
        var messageResultObject = new MessageResultObject
        {
            Id = "wamid.ABCabc123xyz",
            MessageStatus = "sent"
        };

        // Act
        var jsonString = JsonSerializer.Serialize(messageResultObject, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        // Assert
        var expectedJson = JToken.Parse(@"{
                ""id"": ""wamid.ABCabc123xyz"",
                ""message_status"": ""sent""
            }");

        var actualJson = JToken.Parse(jsonString);
        actualJson.Should().BeEquivalentTo(expectedJson);
    }
}