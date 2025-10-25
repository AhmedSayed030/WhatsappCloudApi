using FluentAssertions;
using WhatsappCloudApi.Extensions.Helpers.Contracts;
using WhatsappCloudApi.Meta.Constants;
using WhatsappCloudApi.Meta.Helpers;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.Meta.Test.Helpers;

public class MediaServiceUrlHelperTest
{
    private readonly WhatsappOptions _options;
    private readonly IMediaServiceUrlHelper _urlHelper;

    public MediaServiceUrlHelperTest()
    {
        _options = new WhatsappOptions
        {
            PhoneId = "1234567890",
            ApiVersion = "v18.0"
        };

        _urlHelper = new MediaServiceUrlHelper(_options);
    }

    [Fact]
    public void GetUploadMediaUrl_ShouldUseCorrectConstants()
    {
        // Act
        var result = _urlHelper.GetUploadMediaUrl();

        // Assert
        result.Should().Contain(WhatsappCloudApiConstants.BaseUrl);
        result.Should().Contain(_options.ApiVersion);
        result.Should().Contain(_options.PhoneId);
        result.Should().Contain(WhatsappCloudApiConstants.UploadMedia);

        var expectedUrl =
            $"{WhatsappCloudApiConstants.BaseUrl}/{_options.ApiVersion}/{_options.PhoneId}/{WhatsappCloudApiConstants.UploadMedia}";
        result.Should().Be(expectedUrl);
    }

    [Fact]
    public void GetRetrieveMediaUrl_ShouldUseCorrectConstants()
    {
        // Arrange
        var mediaId = "123456789";

        // Act
        var result = _urlHelper.GetRetrieveMediaUrl(mediaId);

        // Assert
        result.Should().Contain(_options.ApiVersion);
        result.Should().Contain(mediaId);
        var expectedUrl = $"{WhatsappCloudApiConstants.BaseUrl}/{_options.ApiVersion}/{mediaId}";
        result.Should().Be(expectedUrl);
    }

    [Fact]
    public void GetRetrieveMediaWithPhoneIdUrl_ShouldUseCorrectConstants()
    {
        // Arrange
        var mediaId = "123456789";

        // Act
        var result = _urlHelper.GetRetrieveMediaWithPhoneIdUrl(mediaId);

        // Assert
        result.Should().Contain(_options.ApiVersion);
        result.Should().Contain(_options.PhoneId);
        result.Should().Contain(mediaId);
        var expectedUrl =
            $"{WhatsappCloudApiConstants.BaseUrl}/{_options.ApiVersion}/{mediaId}?phone_number_id={_options.PhoneId}";
        result.Should().Be(expectedUrl);
    }
}