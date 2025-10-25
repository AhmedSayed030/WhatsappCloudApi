using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using WhatsappCloudApi.DependencyInjection.Services;
using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.DependencyInjection.Tests.Services;

public class DependencyServiceImplementationsTests
{

    [Fact]
    public void DependencyWhatsappMessageService_UsesOptionsSnapshot()
    {
        // Arrange
        var options = new WhatsappOptions
        {
            ApiVersion = "v24.0",
            PhoneId = "test-phone-id",
            AccessToken = "test-token"
        };
            
        var mockOptionsSnapshot = new Mock<IOptionsSnapshot<WhatsappOptions>>();
        mockOptionsSnapshot.Setup(o => o.Value).Returns(options);
            
        var mockUrlHelper = new Mock<IMessageServiceUrlHelper>();
        var httpClient = new HttpClient();

        // Act
        var service = Activator.CreateInstance(typeof(DependencyWhatsappMessageService), httpClient,
            mockUrlHelper.Object,
            mockOptionsSnapshot.Object);

        // Assert
        service.Should().NotBeNull();
    }

    [Fact]
    public void DependencyWhatsappMediaService_UsesOptionsSnapshot()
    {
        // Arrange
        var options = new WhatsappOptions
        {
            ApiVersion = "v24.0",
            PhoneId = "test-phone-id",
            AccessToken = "test-token"
        };
            
        var mockOptionsSnapshot = new Mock<IOptionsSnapshot<WhatsappOptions>>();
        mockOptionsSnapshot.Setup(o => o.Value).Returns(options);
            
        var mockUrlHelper = new Mock<IMediaServiceUrlHelper>();
        var httpClient = new HttpClient();

        // Act
        var service = Activator.CreateInstance(typeof(DependencyWhatsappMediaService), httpClient,
            mockUrlHelper.Object,
            mockOptionsSnapshot.Object);

        service.Should().NotBeNull();
    }
}