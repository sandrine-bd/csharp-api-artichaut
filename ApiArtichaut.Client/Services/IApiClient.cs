namespace ApiArtichaut.Client.Services;

/// <summary>
/// Defines how to communicate with an API, without exposing the HTTP details.
/// Services depend on this interface so that tests can replace the real client with a fake one.
/// </summary>
public interface IApiClient
{
    /// <summary>
    /// Sends a GET request and converts the JSON response to <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type to deserialize the response into.</typeparam>
    /// <param name="url">The URL to request.</param>
    /// <returns>The deserialized value, or an error code if the request failed.</returns>
    Task<ApiResult<T>> GetAsync<T>(string url) where T : class;
    
    Task<ApiResult<TResponse>> PostAsync<TResponse>(string url, object body) where TResponse : class;

    void SetBearerToken(string token);

}
