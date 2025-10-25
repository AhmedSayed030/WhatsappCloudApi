using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using WhatsappCloudApi.DependencyInjection.Configurers;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.DependencyInjection.Tests.Configurers;

public class WhatsappOptionsConfigurerTests
{
    [Fact]
    public void SetVersion_UpdatesOptionsVersion()
    {
        // Arrange
        var options = new WhatsappOptions();
        var mockOptionsSnapshot = new Mock<IOptionsSnapshot<WhatsappOptions>>();
        mockOptionsSnapshot.Setup(o => o.Value).Returns(options);
            
        var configurer = new WhatsappOptionsConfigurer(mockOptionsSnapshot.Object);
        var expectedVersion = "v25.0";

        // Act
        var result = configurer.SetVersion(expectedVersion);

        // Assert
        options.ApiVersion.Should().Be(expectedVersion);
        result.Should().BeSameAs(configurer);
    }

    [Fact]
    public void SetPhoneId_UpdatesOptionsPhoneId()
    {
        // Arrange
        var options = new WhatsappOptions();
        var mockOptionsSnapshot = new Mock<IOptionsSnapshot<WhatsappOptions>>();
        mockOptionsSnapshot.Setup(o => o.Value).Returns(options);
            
        var configurer = new WhatsappOptionsConfigurer(mockOptionsSnapshot.Object);
        var expectedPhoneId = "test-phone-id-123";

        // Act
        var result = configurer.SetPhoneId(expectedPhoneId);

        // Assert
        options.PhoneId.Should().Be(expectedPhoneId);
        result.Should().BeSameAs(configurer);
    }

    [Fact]
    public void SetAccessToken_UpdatesOptionsAccessToken()
    {
        // Arrange
        var options = new WhatsappOptions();
        var mockOptionsSnapshot = new Mock<IOptionsSnapshot<WhatsappOptions>>();
        mockOptionsSnapshot.Setup(o => o.Value).Returns(options);
            
        var configurer = new WhatsappOptionsConfigurer(mockOptionsSnapshot.Object);
        var expectedToken = "test-access-token-123";

        // Act
        var result = configurer.SetAccessToken(expectedToken);

        // Assert
        options.AccessToken.Should().Be(expectedToken);
        result.Should().BeSameAs(configurer);
    }

    [Fact]
    public void Configurer_CanBeChained()
    {
        // Arrange
        var options = new WhatsappOptions();
        var mockOptionsSnapshot = new Mock<IOptionsSnapshot<WhatsappOptions>>();
        mockOptionsSnapshot.Setup(o => o.Value).Returns(options);
            
        var configurer = new WhatsappOptionsConfigurer(mockOptionsSnapshot.Object);
            
        var expectedVersion = "v25.0";
        var expectedPhoneId = "test-phone-id-123";
        var expectedToken = "test-access-token-123";

        // Act
        configurer
            .SetVersion(expectedVersion)
            .SetPhoneId(expectedPhoneId)
            .SetAccessToken(expectedToken);

        // Assert
        options.ApiVersion.Should().Be(expectedVersion);
        options.PhoneId.Should().Be(expectedPhoneId);
        options.AccessToken.Should().Be(expectedToken);
    }
}