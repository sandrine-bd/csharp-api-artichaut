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
    Unknown = 4,
    InvalidPeriod = 5,
    BadRequest = 400,
    Unauthorized = 401,
    Forbidden = 403,
    NotFound = 404,
    Conflict = 409,
    ServerError = 500,
}

/// <summary>
/// Holds the outcome of an API call: a value when <see cref="Error"/> is
/// <see cref="ApiError.None"/>, otherwise an error code.
/// </summary>
public record ApiResult<T>(T? Value, ApiError Error, string? Message = null) where T : class
{
    /// <summary>
    /// Creates a successful result containing the given value.
    /// </summary>
    public static ApiResult<T> Success(T value) => new(value, ApiError.None);
    /// <summary>
    /// Creates a failed result containing the given error.
    /// </summary>
    public static ApiResult<T> Failure(ApiError error, string? message = null) => new(null, error, message);

    /// <summary>
    /// True when the call succeeded (no error).
    /// </summary>
    public bool IsSuccess => Error == ApiError.None;
}
