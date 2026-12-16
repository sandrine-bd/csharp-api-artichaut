namespace ApiArtichaut.Client.Services;

/// <summary>
/// Lists the errors that can occur when calling the API.
/// </summary>
public enum ApiError
{
    None = 0,
    Network = 1,
    EmptyResponse = 2,
    InvalidResponse = 3,
    Unauthorized = 4
}

/// <summary>
/// Holds the outcome of an API call: a value when <see cref="Error"/> is
/// <see cref="ApiError.None"/>, otherwise an error code.
/// </summary>
public record ApiResult<T>(T? Value, ApiError Error) where T : class
{
    /// <summary>
    /// Creates a successful result containing the given value.
    /// </summary>
    public static ApiResult<T> Success(T value) => new(value, ApiError.None);
    
    /// <summary>
    /// Creates a failed result containing the given error.
    /// </summary>
    public static ApiResult<T> Failure(ApiError error) => new(null, error);
    
    /// <summary>
    /// True when the call succeeded (no error).
    /// </summary>
    public bool IsSuccess => Error == ApiError.None;
}
