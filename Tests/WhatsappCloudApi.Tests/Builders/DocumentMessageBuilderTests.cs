using FluentAssertions;
using WhatsappCloudApi.Builders.Message;
using WhatsappCloudApi.Messages.Types;

namespace WhatsappCloudApi.Tests.Builders;

public class DocumentMessageBuilderTests
{
    [Fact]
    public void Create_ReturnsNewInstance()
    {
        // Act
        var builder = DocumentMessageBuilder.Create();
            
        // Assert
        builder.Should().NotBeNull();
        builder.Should().BeOfType<DocumentMessageBuilder>();
    }
        
    [Fact]
    public void Caption_SetsDocumentCaption()
    {
        // Arrange
        var caption = "Test document caption";
        var builder = DocumentMessageBuilder.Create();
            
        // Act
        var result = builder.Caption(caption);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Document.Caption.Should().Be(caption);
    }
        
    [Fact]
    public void Filename_SetsDocumentFilename()
    {
        // Arrange
        var filename = "document.pdf";
        var builder = DocumentMessageBuilder.Create();
            
        // Act
        var result = builder.Filename(filename);
            
        // Assert
        result.Should().BeSameAs(builder); 
        builder.Build().Document.Filename.Should().Be(filename);
    }
        
    [Fact]
    public void Id_SetsDocumentId()
    {
        // Arrange
        var documentId = "123456789";
        var builder = DocumentMessageBuilder.Create();
            
        // Act
        var result = builder.Id(documentId);
            
        // Assert
        result.Should().BeSameAs(builder); 
        var message = builder.Build();
        message.Document.Reference.Key.Should().Be(documentId);
        message.Document.Reference.Type.Should().Be(MediaReferenceType.Id);
    }
        
    [Fact]
    public void Url_SetsDocumentUrl()
    {
        // Arrange
        var documentUrl = "https://example.com/document.pdf";
        var builder = DocumentMessageBuilder.Create();
            
        // Act
        var result = builder.Url(documentUrl);
            
        // Assert
        result.Should().BeSameAs(builder); 
        var message = builder.Build();
        message.Document.Reference.Key.Should().Be(documentUrl);
        message.Document.Reference.Type.Should().Be(MediaReferenceType.Link);
    }
        
    [Fact]
    public void Build_WithAllProperties_ReturnsCompleteMessage()
    {
        // Arrange & Act
        var message = DocumentMessageBuilder.Create()
            .To("1234567890")
            .Url("https://example.com/document.pdf")
            .Caption("Test caption")
            .Filename("sample.pdf")
            .Build();
            
        // Assert
        message.Should().NotBeNull();
        message.To.Should().Be("1234567890");
        message.Document.Reference.Key.Should().Be("https://example.com/document.pdf");
        message.Document.Reference.Type.Should().Be(MediaReferenceType.Link);
        message.Document.Caption.Should().Be("Test caption");
        message.Document.Filename.Should().Be("sample.pdf");
    }
}