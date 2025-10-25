using FluentAssertions;
using WhatsappCloudApi.Meta.Constants;

namespace WhatsappCloudApi.Meta.Test.Constants;

public class WhatsappCloudApiConstantsTests
{
    [Fact]
    public void Constants_ShouldHaveExpectedValues()
    {
        // Assert
        WhatsappCloudApiConstants.BaseUrl.Should().Be("https://graph.facebook.com");
        WhatsappCloudApiConstants.SendMessageEndpoint.Should().Be("messages");
        WhatsappCloudApiConstants.MarkAsRead.Should().Be("messages");
        WhatsappCloudApiConstants.UploadMedia.Should().Be("media");
        WhatsappCloudApiConstants.MessagingProduct.Should().Be("whatsapp");
    }
}