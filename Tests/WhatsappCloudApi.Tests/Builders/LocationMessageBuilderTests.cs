using FluentAssertions;
using WhatsappCloudApi.Builders.Message;

namespace WhatsappCloudApi.Tests.Builders;

public class LocationMessageBuilderTests
{
    [Fact]
    public void Create_ReturnsNewInstance()
    {
        // Act
        var builder = LocationMessageBuilder.Create();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<LocationMessageBuilder>();
    }
        
    [Fact]
    public void Latitude_SetsLocationLatitude()
    {
        // Arrange
        var latitude = 41.40338;
        var builder = LocationMessageBuilder.Create();
            
        // Act
        var result = builder.Latitude(latitude);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Location.Latitude.Should().Be(latitude);
    }
        
    [Fact]
    public void Longitude_SetsLocationLongitude()
    {
        // Arrange
        var longitude = 2.17403;
        var builder = LocationMessageBuilder.Create();
            
        // Act
        var result = builder.Longitude(longitude);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Location.Longitude.Should().Be(longitude);
    }
        
    [Fact]
    public void Name_SetsLocationName()
    {
        // Arrange
        var name = "Test Location";
        var builder = LocationMessageBuilder.Create();
            
        // Act
        var result = builder.Name(name);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Location.Name.Should().Be(name);
    }
        
    [Fact]
    public void Address_SetsLocationAddress()
    {
        // Arrange
        var address = "123 Test Street, Test City";
        var builder = LocationMessageBuilder.Create();
            
        // Act
        var result = builder.Address(address);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Location.Address.Should().Be(address);
    }
        
    [Fact]
    public void Build_WithAllProperties_ReturnsCompleteMessage()
    {
        // Arrange & Act
        var message = LocationMessageBuilder.Create()
            .To("1234567890")
            .Latitude(41.40338)
            .Longitude(2.17403)
            .Name("Test Location")
            .Address("123 Test Street")
            .Build();
            
        // Assert
        message.Should().NotBeNull();
        message.To.Should().Be("1234567890");
        message.Location.Latitude.Should().Be(41.40338);
        message.Location.Longitude.Should().Be(2.17403);
        message.Location.Name.Should().Be("Test Location");
        message.Location.Address.Should().Be("123 Test Street");
    }
}