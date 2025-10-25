using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using WhatsappCloudApi.DependencyInjection.Builders;
using WhatsappCloudApi.DependencyInjection.Configurers.Contracts;
using WhatsappCloudApi.Services.Contracts;

namespace WhatsappCloudApi.Meta.DependencyInjection.Tset.Builders;

public class WhatsappServiceBuilderTests
{
    [Fact]
    public void Constructor_CreatesServiceScope()
    {
        // Arrange
        var services = new ServiceCollection();
        var mockConfigurer = new Mock<IWhatsappOptionsConfigurer>();
        services.AddSingleton(mockConfigurer.Object);
        var serviceProvider = services.BuildServiceProvider();

        // Act
        var builder = new WhatsappServiceBuilder(serviceProvider);

        // Assert
        builder.ServiceProvider.Should().NotBeNull();
    }

    [Fact]
    public void SetVersion_CallsConfigurer()
    {
        // Arrange
        var services = new ServiceCollection();
        var mockConfigurer = new Mock<IWhatsappOptionsConfigurer>();
        mockConfigurer
            .Setup(c => c.SetVersion(It.IsAny<string>()))
            .Returns(mockConfigurer.Object);
        services.AddSingleton(mockConfigurer.Object);
        var serviceProvider = services.BuildServiceProvider();
        var builder = new WhatsappServiceBuilder(serviceProvider);
        var testVersion = "v24.0";

        // Act
        builder.SetVersion(testVersion);

        // Assert
        mockConfigurer.Verify(c => c.SetVersion(testVersion), Times.Once);
    }

    [Fact]
    public void SetPhoneId_CallsConfigurer()
    {
        // Arrange
        var services = new ServiceCollection();
        var mockConfigurer = new Mock<IWhatsappOptionsConfigurer>();
        mockConfigurer
            .Setup(c => c.SetPhoneId(It.IsAny<string>()))
            .Returns(mockConfigurer.Object);
        services.AddSingleton(mockConfigurer.Object);
        var serviceProvider = services.BuildServiceProvider();
        var builder = new WhatsappServiceBuilder(serviceProvider);
        var testPhoneId = "test-phone-id";

        // Act
        builder.SetPhoneId(testPhoneId);

        // Assert
        mockConfigurer.Verify(c => c.SetPhoneId(testPhoneId), Times.Once);
    }

    [Fact]
    public void SetAccessToken_CallsConfigurer()
    {
        // Arrange
        var services = new ServiceCollection();
        var mockConfigurer = new Mock<IWhatsappOptionsConfigurer>();
        mockConfigurer
            .Setup(c => c.SetAccessToken(It.IsAny<string>()))
            .Returns(mockConfigurer.Object);
        services.AddSingleton(mockConfigurer.Object);
        var serviceProvider = services.BuildServiceProvider();
        var builder = new WhatsappServiceBuilder(serviceProvider);
        var testToken = "test-token";

        // Act
        builder.SetAccessToken(testToken);

        // Assert
        mockConfigurer.Verify(c => c.SetAccessToken(testToken), Times.Once);
    }

    [Fact]
    public void BuildService_ReturnsRegisteredService()
    {
        // Arrange
        var services = new ServiceCollection();
        var mockConfigurer = new Mock<IWhatsappOptionsConfigurer>();
        services.AddSingleton(mockConfigurer.Object);
        var mockService = new Mock<IWhatsappMessageService>();
        services.AddSingleton(mockService.Object);
        var serviceProvider = services.BuildServiceProvider();
        var builder = new WhatsappServiceBuilder(serviceProvider);

        // Act
        var service = builder.BuildService<IWhatsappMessageService>();

        // Assert
        service.Should().NotBeNull();
        service.Should().BeSameAs(mockService.Object);
    }
    
    
    [Fact]
    public void BuilderPattern_CanBeChained()
    {
        // Arrange
        var services = new ServiceCollection();
        var mockConfigurer = new Mock<IWhatsappOptionsConfigurer>();
        mockConfigurer
            .Setup(c => c.SetVersion(It.IsAny<string>()))
            .Returns(mockConfigurer.Object);
        mockConfigurer
            .Setup(c => c.SetPhoneId(It.IsAny<string>()))
            .Returns(mockConfigurer.Object);
        mockConfigurer
            .Setup(c => c.SetAccessToken(It.IsAny<string>()))
            .Returns(mockConfigurer.Object);

        services.AddSingleton(mockConfigurer.Object);
        var mockService = new Mock<IWhatsappMessageService>();
        services.AddSingleton(mockService.Object);
        var serviceProvider = services.BuildServiceProvider();

        // Act (chain operations)
        var service = new WhatsappServiceBuilder(serviceProvider)
            .SetVersion("v24.0")
            .SetPhoneId("test-phone")
            .SetAccessToken("test-token")
            .BuildService<IWhatsappMessageService>();

        // Assert
        service.Should().NotBeNull();
        service.Should().BeSameAs(mockService.Object);
        mockConfigurer.Verify(c => c.SetVersion("v24.0"), Times.Once);
        mockConfigurer.Verify(c => c.SetPhoneId("test-phone"), Times.Once);
        mockConfigurer.Verify(c => c.SetAccessToken("test-token"), Times.Once);
    }
}