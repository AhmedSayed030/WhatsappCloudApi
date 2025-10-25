using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using WhatsappCloudApi.DependencyInjection.Configurers.Contracts;
using WhatsappCloudApi.DependencyInjection.Extensions;

namespace WhatsappCloudApi.DependencyInjection.Tests.Extensions;

public class IServiceProviderExtensionsTests
{
    [Fact]
    public void GetWhatsappOptionsConfigurer_GetsService()
    {
        // Arrange
        var mockConfigurer = new Mock<IWhatsappOptionsConfigurer>();
        var services = new ServiceCollection();
        services.AddSingleton(mockConfigurer.Object);
        var serviceProvider = services.BuildServiceProvider();

        // Act
        var configurer = serviceProvider.GetWhatsappOptionsConfigurer();

        // Assert
        configurer.Should().NotBeNull();
        configurer.Should().BeSameAs(mockConfigurer.Object);
    }

    [Fact]
    public void GetWhatsappOptionsConfigurer_WhenNotRegistered_ThrowsException()
    {
        // Arrange
        var services = new ServiceCollection();
        var serviceProvider = services.BuildServiceProvider();

        // Act & Assert
        FluentActions.Invoking(() => serviceProvider.GetWhatsappOptionsConfigurer())
            .Should().Throw<InvalidOperationException>();
    }
}