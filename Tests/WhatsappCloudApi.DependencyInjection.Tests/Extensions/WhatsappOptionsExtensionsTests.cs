using FluentAssertions;
using WhatsappCloudApi.DependencyInjection.Extensions;
using WhatsappCloudApi.Options;

namespace WhatsappCloudApi.DependencyInjection.Tests.Extensions;

public class WhatsappOptionsExtensionsTests
{
    [Fact]
    public void Copy_CreatesCopyWithSameValues()
    {
        // Arrange
        var original = new WhatsappOptions
        {
            ApiVersion = "v24.0",
            PhoneId = "original-phone-id",
            AccessToken = "original-token"
        };

        // Act
        var copy = original.Copy();

        // Assert
        copy.Should().NotBeSameAs(original);
        copy.ApiVersion.Should().Be(original.ApiVersion);
        copy.PhoneId.Should().Be(original.PhoneId);
        copy.AccessToken.Should().Be(original.AccessToken);
    }

    [Fact]
    public void Copy_ChangingCopyDoesNotAffectOriginal()
    {
        // Arrange
        var original = new WhatsappOptions
        {
            ApiVersion = "v24.0",
            PhoneId = "original-phone-id",
            AccessToken = "original-token"
        };

        // Act
        var copy = original.Copy();
        copy.ApiVersion = "v25.0";
        copy.PhoneId = "new-phone-id";
        copy.AccessToken = "new-token";

        // Assert
        original.ApiVersion.Should().Be("v24.0");
        original.PhoneId.Should().Be("original-phone-id");
        original.AccessToken.Should().Be("original-token");
    }
}