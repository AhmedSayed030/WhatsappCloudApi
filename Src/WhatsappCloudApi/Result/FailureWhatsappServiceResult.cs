using WhatsappCloudApi.Result.Models;

namespace WhatsappCloudApi.Result;

/// <summary>
/// Represents a failed result from a Whatsapp service operation.
/// </summary>
public class FailureWhatsappServiceResult : IWhatsappServiceResult
{
    /// <summary>
    /// Gets a value indicating whether the operation was successful. Always returns false for this implementation.
    /// </summary>
    public bool IsSuccess => false;
    
    /// <summary>
    /// Gets the error details associated with the failed operation.
    /// </summary>
    public ErrorResult ErrorDetails { get; init; }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="FailureWhatsappServiceResult"/> class with the specified error details.
    /// </summary>
    /// <param name="error">The error details.</param>
    protected FailureWhatsappServiceResult(ErrorResult error)
    {
        ErrorDetails = error;
    }
    
    /// <summary>
    /// Creates a new instance of the <see cref="FailureWhatsappServiceResult"/> with the specified error details.
    /// </summary>
    /// <param name="error">The error details.</param>
    /// <returns>A new <see cref="FailureWhatsappServiceResult"/> instance.</returns>
    public static FailureWhatsappServiceResult Failure(ErrorResult error)
    {
        return new FailureWhatsappServiceResult(error);
    }
}