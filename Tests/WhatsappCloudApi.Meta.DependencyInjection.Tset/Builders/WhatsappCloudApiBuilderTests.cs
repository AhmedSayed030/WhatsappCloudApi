using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using WhatsappCloudApi.DependencyInjection.Services;
using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Meta.DependencyInjection.Extensions;
using WhatsappCloudApi.Meta.DependencyInjection.Helpers;
using WhatsappCloudApi.Options;
using WhatsappCloudApi.Services.Contracts;

namespace WhatsappCloudApi.Meta.DependencyInjection.Tset.Builders;

public class WhatsappCloudApiBuilderTests
{
    private class CustomMessageServiceUrlHelper : IMessageServiceUrlHelper
    {
        public string GetSendMessageUrl()
        {
            return string.Empty;
        }

        public string GetMarkAsReadUrl()
        {
            return string.Empty;
        }
    }
    
    private class CustomMediaServiceUrlHelper : IMediaServiceUrlHelper
    {
        public string GetUploadMediaUrl()
        {
            return string.Empty;
        }

        public string GetRetrieveMediaUrl(string mediaId)
        {
            return string.Empty;
        }

        public string GetRetrieveMediaWithPhoneIdUrl(string mediaId)
        {
            return string.Empty;
        }
    }

    [Fact]
    public void AddOptions_ShouldConfigureWhatsappOptions()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = services.AddWhatsappCloudApi();

        // Act
        var result = builder.AddOptions(options =>
        {
            options.PhoneId = "testPhoneId";
        });

        // Assert
        result.Should().BeSameAs(builder);
        // Verify service registrations
        var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<WhatsappOptions>>()
            .Value;
        options.PhoneId.Should().Be("testPhoneId");
    }

    [Fact]
    public void AddMessagingService_ShouldRegisterDefaultServices()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = services.AddWhatsappCloudApi();
        
        // Act
        var result = builder.AddMessagingService();

        // Assert
        result.Should().BeSameAs(builder);
        // Verify service registrations
        var serviceProvider = services.BuildServiceProvider();
        var messageService = serviceProvider.GetService<IWhatsappMessageService>();
        var urlHelper = serviceProvider.GetService<IMessageServiceUrlHelper>();

        messageService.Should().NotBeNull();
        urlHelper.Should().NotBeNull();
        messageService.Should().BeOfType<DependencyWhatsappMessageService>();
        urlHelper.Should().BeOfType<DependencyMessageServiceUrlHelper>();
    }

    [Fact]
    public void AddMessagingService_WithCustomUrlHelper_ShouldRegisterCustomHelper()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = services.AddWhatsappCloudApi();

        // Act
        var result = builder.AddMessagingService<CustomMessageServiceUrlHelper>();

        // Assert
        result.Should().BeSameAs(builder);
        // Verify service registrations
        var serviceProvider = services.BuildServiceProvider();
        var messageService = serviceProvider.GetService<IWhatsappMessageService>();
        var urlHelper = serviceProvider.GetService<IMessageServiceUrlHelper>();

        messageService.Should().NotBeNull();
        urlHelper.Should().NotBeNull();
        messageService.Should().BeOfType<DependencyWhatsappMessageService>();
        urlHelper.Should().BeOfType<CustomMessageServiceUrlHelper>();
    }

    [Fact]
    public void AddMediaService_ShouldRegisterDefaultServices()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = services.AddWhatsappCloudApi();

        // Act
        var result = builder.AddMediaService();

        // Assert
        result.Should().BeSameAs(builder);
        // Verify service registrations
        var serviceProvider = services.BuildServiceProvider();
        var mediaService = serviceProvider.GetService<IWhatsappMediaService>();
        var urlHelper = serviceProvider.GetService<IMediaServiceUrlHelper>();

        mediaService.Should().NotBeNull();
        urlHelper.Should().NotBeNull();
        mediaService.Should().BeOfType<DependencyWhatsappMediaService>();
        urlHelper.Should().BeOfType<DependencyMediaServiceUrlHelper>();
    }

    [Fact]
    public void AddMediaService_WithCustomUrlHelper_ShouldRegisterCustomHelper()
    {
        // Arrange
        var services = new ServiceCollection();
        var builder = services.AddWhatsappCloudApi();

        // Act
        var result = builder.AddMediaService<CustomMediaServiceUrlHelper>();

        // Assert
        result.Should().BeSameAs(builder);
        // Verify service registrations
        var serviceProvider = services.BuildServiceProvider();
        var mediaService = serviceProvider.GetService<IWhatsappMediaService>();
        var urlHelper = serviceProvider.GetService<IMediaServiceUrlHelper>();

        mediaService.Should().NotBeNull();
        urlHelper.Should().NotBeNull();
        mediaService.Should().BeOfType<DependencyWhatsappMediaService>();
        urlHelper.Should().BeOfType<CustomMediaServiceUrlHelper>();
    }
}