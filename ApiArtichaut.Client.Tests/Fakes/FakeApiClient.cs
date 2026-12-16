using ApiArtichaut.Client.Services;

namespace ApiArtichaut.Client.Tests.Fakes;

/// <summary>
/// Replaces the real API client when testing services: returns a predefined value or error.
/// </summary>
public class FakeApiClient(object? value, ApiError error = ApiError.None) : IApiClient
{
    /// <summary>
    /// Gets the last requested URL, to check what the service sends.
    /// </summary>
    public string? LastUrl { get; private set; }

    public Task<ApiResult<T>> GetAsync<T>(string url) where T : class
    {
        LastUrl = url;
        return Task.FromResult(new ApiResult<T>((T?)value, error));
    }

    public Task<ApiResult<TResponse>> PostAsync<TResponse>(string url, object body) where TResponse : class
    {
        LastUrl = url;
        return Task.FromResult(new ApiResult<TResponse>((TResponse?)value, error));
    }

    public void SetBearerToken(string token)
    {
        // Nothing to send: the fake never calls the API
    }
}
