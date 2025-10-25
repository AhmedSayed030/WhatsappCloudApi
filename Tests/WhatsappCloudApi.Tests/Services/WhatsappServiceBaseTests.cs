using FluentAssertions;
using WhatsappCloudApi.Options;
using WhatsappCloudApi.Services;

namespace WhatsappCloudApi.Tests.Services;

public class WhatsappServiceBaseTests
{
    private class TestWhatsappService : WhatsappServiceBase
    {
        public TestWhatsappService(HttpClient httpClient, WhatsappOptions options) 
            : base(httpClient, options)
        {
        }

        public HttpClient GetClient() => Client;
            
        public WhatsappOptions GetOptions() => Options;
            
        public void CallAddAuthHeader() => AddAuthHeader();
    }

    [Fact]
    public void Constructor_SetsProperties_Correctly()
    {
        // Arrange
        var httpClient = new HttpClient();
        var options = new WhatsappOptions
        {
            PhoneId = "1234567890",
            AccessToken = "test_token",
            ApiVersion = "v16.0"
        };

        // Act
        var service = new TestWhatsappService(httpClient, options);

        // Assert
        service.GetClient().Should().BeSameAs(httpClient);
        service.GetOptions().Should().BeSameAs(options);
    }

    [Fact]
    public void AddAuthHeader_WhenNotSet_AddsAuthorizationHeader()
    {
        // Arrange
        var httpClient = new HttpClient();
        var options = new WhatsappOptions
        {
            PhoneId = "1234567890",
            AccessToken = "test_token",
            ApiVersion = "v16.0"
        };
        var service = new TestWhatsappService(httpClient, options);

        // Act
        service.CallAddAuthHeader();

        // Assert
        var authHeader = httpClient.DefaultRequestHeaders.Authorization;
        authHeader.Should().NotBeNull();
        authHeader.Scheme.Should().Be("Bearer");
        authHeader.Parameter.Should().Be("test_token");
    }

    [Fact]
    public void AddAuthHeader_WhenAlreadySet_DoesNotChangeHeader()
    {
        // Arrange
        var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "initial_token");
            
        var options = new WhatsappOptions
        {
            PhoneId = "1234567890",
            AccessToken = "test_token",
            ApiVersion = "v16.0"
        };
        var service = new TestWhatsappService(httpClient, options);

        // Act
        service.CallAddAuthHeader();

        // Assert
        var authHeader = httpClient.DefaultRequestHeaders.Authorization;
        authHeader.Should().NotBeNull();
        authHeader.Scheme.Should().Be("Bearer");
        authHeader.Parameter.Should().Be("initial_token");
    }
}