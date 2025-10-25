using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using WhatsappCloudApi.DependencyInjection.Builders;
using WhatsappCloudApi.DependencyInjection.Builders.Contracts;
using WhatsappCloudApi.DependencyInjection.Configurers;
using WhatsappCloudApi.DependencyInjection.Configurers.Contracts;

namespace WhatsappCloudApi.DependencyInjection.Tests.Extensions;

public class WhatsappClintApiServiceCollectionExtensionsTests
{
    [Fact]
    public void AddWhatsappCloudApi_RegistersAllServices()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddWhatsappCloudApi();
        var serviceProvider = services.BuildServiceProvider();

        // Assert
        serviceProvider.GetService<IWhatsappOptionsConfigurer>().Should().NotBeNull();
        serviceProvider.GetService<IWhatsappServiceBuilder>().Should().NotBeNull();
    }

    [Fact]
    public void AddWhatsappCloudApi_RegistersServicesWithCorrectLifetimes()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddWhatsappCloudApi();

        // Assert
        AssertServiceLifetime<IWhatsappOptionsConfigurer, WhatsappOptionsConfigurer>(services, ServiceLifetime.Scoped);
        AssertServiceLifetime<IWhatsappServiceBuilder, WhatsappServiceBuilder>(services, ServiceLifetime.Transient);
    }

    [Fact]
    public void AddWhatsappCloudApi_RegistersHttpClient()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddWhatsappCloudApi();
        var serviceProvider = services.BuildServiceProvider();
        var httpClientFactory = serviceProvider.GetRequiredService<IHttpClientFactory>();

        // Assert
        httpClientFactory.Should().NotBeNull();
        var client = httpClientFactory.CreateClient();
        client.Should().NotBeNull();
    }

    private static void AssertServiceLifetime<TService, TImplementation>(
        IServiceCollection services, 
        ServiceLifetime expectedLifetime)
    {
        var serviceDescriptor = services.FirstOrDefault(
            sd => sd.ServiceType == typeof(TService) && sd.ImplementationType == typeof(TImplementation));
            
        serviceDescriptor.Should().NotBeNull();
        serviceDescriptor.Lifetime.Should().Be(expectedLifetime);
    }
}