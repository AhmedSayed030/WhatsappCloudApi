namespace WhatsappCloudApi.Result;

/// <summary>
/// Represents a successful result from a WhatsApp service operation.
/// </summary>
public class SuccessWhatsappServiceResult : IWhatsappServiceResult
{
    /// <summary>
    /// Gets a value indicating whether the operation was successful.
    /// Always returns true for this implementation.
    /// </summary>
    public bool IsSuccess => true;
    
    /// <summary>
    /// Creates a new instance of <see cref="SuccessWhatsappServiceResult"/>.
    /// </summary>
    /// <returns>A new <see cref="SuccessWhatsappServiceResult"/> instance.</returns>
    public static SuccessWhatsappServiceResult Success()
    {
        return new SuccessWhatsappServiceResult();
    }
}
/// <summary>
/// Represents a successful result from a WhatsApp service operation with associated data.
/// </summary>
/// <typeparam name="TSuccessResultModel">The type of data associated with the successful result.</typeparam>
public class SuccessWhatsappServiceResult<TSuccessResultModel> : SuccessWhatsappServiceResult 
    where TSuccessResultModel : class, ISuccessResult
{
    /// <summary>
    /// Gets the data associated with the successful result.
    /// </summary>
    public TSuccessResultModel Data { get; init; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SuccessWhatsappServiceResult{TSuccessResultModel}"/> class.
    /// </summary>
    /// <param name="data">The data associated with the successful result.</param>
    public SuccessWhatsappServiceResult(TSuccessResultModel data)
    {
        Data = data;
    }

    /// <summary>
    /// Creates a new instance of <see cref="SuccessWhatsappServiceResult{TSuccessResultModel}"/> with the specified data.
    /// </summary>
    /// <param name="data">The data to associate with the successful result.</param>
    /// <returns>A new <see cref="SuccessWhatsappServiceResult{TSuccessResultModel}"/> instance with the specified data.</returns>
    public static SuccessWhatsappServiceResult<TSuccessResultModel> Success(TSuccessResultModel data)
    {
        return new SuccessWhatsappServiceResult<TSuccessResultModel>(data);
    }
}