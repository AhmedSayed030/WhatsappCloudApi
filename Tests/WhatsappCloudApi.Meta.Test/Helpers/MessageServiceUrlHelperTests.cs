using FluentAssertions;
using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Meta.Constants;
using WhatsappCloudApi.Meta.Helpers;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.Meta.Test.Helpers;

public class MessageServiceUrlHelperTests
{
    private readonly WhatsappOptions _options;
    private readonly IMessageServiceUrlHelper _urlHelper;

    public MessageServiceUrlHelperTests()
    {
        _options = new WhatsappOptions
        {
            PhoneId = "1234567890",
            ApiVersion = "v18.0"
        };
                
        _urlHelper = new MessageServiceUrlHelper(_options);
    }
        
    [Fact]
    public void GetSendMessageUrl_ShouldUseCorrectConstants()
    {
        // Act
        var result = _urlHelper.GetSendMessageUrl();

        // Assert
        result.Should().Contain(WhatsappCloudApiConstants.BaseUrl);
        result.Should().Contain(_options.ApiVersion);
        result.Should().Contain(_options.PhoneId);
        result.Should().Contain(WhatsappCloudApiConstants.SendMessageEndpoint);
            
        var expectedUrl = $"{WhatsappCloudApiConstants.BaseUrl}/{_options.ApiVersion}/{_options.PhoneId}/{WhatsappCloudApiConstants.SendMessageEndpoint}";
        result.Should().BeEquivalentTo(expectedUrl);
    }
    
    [Fact]
    public void GetMarkAsReadUrl_ShouldUseCorrectConstants()
    {
        // Act
        var result = _urlHelper.GetMarkAsReadUrl();

        // Assert
        result.Should().Contain(WhatsappCloudApiConstants.BaseUrl);
        result.Should().Contain(_options.ApiVersion);
        result.Should().Contain(_options.PhoneId);
        result.Should().Contain(WhatsappCloudApiConstants.MarkAsRead);
            
        var expectedUrl = $"{WhatsappCloudApiConstants.BaseUrl}/{_options.ApiVersion}/{_options.PhoneId}/{WhatsappCloudApiConstants.MarkAsRead}";
        result.Should().BeEquivalentTo(expectedUrl);
    }
}