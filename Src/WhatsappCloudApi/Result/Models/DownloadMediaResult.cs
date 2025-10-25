namespace WhatsappCloudApi.Result.Models;

/// <summary>
/// Represents the result of a media download operation from the WhatsApp Cloud API.
/// Provides access to the downloaded media content as a Stream and implements both
/// synchronous and asynchronous disposal patterns.
/// </summary>
public class DownloadMediaResult : ISuccessResult , IDisposable, IAsyncDisposable
{
    /// <summary>
    /// Gets the stream containing the downloaded media content.
    /// </summary>
    public Stream Stream { get; init; } = null!;

    /// <summary>
    /// Disposes the underlying Stream resource.
    /// </summary>
    public void Dispose()
    {
        Stream.Dispose();
    }

    /// <summary>
    /// Asynchronously disposes the underlying Stream resource.
    /// </summary>
    /// <returns>A ValueTask representing the asynchronous dispose operation.</returns>
    public async ValueTask DisposeAsync()
    {
        await Stream.DisposeAsync();
    }
}