using Newtonsoft.Json;

namespace ApiArtichaut.Client.Services;

/// <summary>
/// Sends real HTTP requests to the API and deserializes the JSON responses into DTOs.
/// </summary>
public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Creates a client that uses the given <see cref="HttpClient"/>.
    /// </summary>
    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<ApiResult<T>> GetAsync<T>(string url) where T : class
    {
        try
        {
            string json = await _httpClient.GetStringAsync(url); // download the JSON
            if (string.IsNullOrWhiteSpace(json))
            {
                return ApiResult<T>.Failure(ApiError.EmptyResponse);
            }

            T? value = JsonConvert.DeserializeObject<T>(json); // convert it to a C# object
            return value is null
                ? ApiResult<T>.Failure(ApiError.InvalidResponse)
                : ApiResult<T>.Success(value);
        }
        // Convert exceptions into error codes
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            // No network, HTTP error status (404, 500...) or timeout
            return ApiResult<T>.Failure(ApiError.Network);
        }
        catch (JsonException)
        {
            return ApiResult<T>.Failure(ApiError.InvalidResponse);
        }
    }
}
