using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace ApiArtichaut.Client.Services;

/// <summary>
/// Sends real HTTP requests to the API and deserializes the JSON responses into DTOs.
/// </summary>
public class ApiClient : IApiClient
{
    /// <summary>
    /// Creates a client that uses the given <see cref="HttpClient"/>.
    /// </summary>
    private readonly HttpClient _httpClient;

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
    
    /// <inheritdoc />
    public async Task<ApiResult<TResponse>> PostAsync<TResponse>(string url, object body) where TResponse : class
    {
        try
        {
            var content = new StringContent(
                JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode(); // throws HttpRequestException on 4xx/5xx

            string json = await response.Content.ReadAsStringAsync();
            return Deserialize<TResponse>(json);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            return ApiResult<TResponse>.Failure(ToError(e));
        }
    }

    /// <inheritdoc />
    public void SetBearerToken(string token)
    {
        // Sent automatically with every following request
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    // Shared by GET and POST
    private static ApiResult<T> Deserialize<T>(string json) where T : class
    {
        if (string.IsNullOrWhiteSpace(json))
            return ApiResult<T>.Failure(ApiError.EmptyResponse);

        try
        {
            T? value = JsonConvert.DeserializeObject<T>(json);
            return value is null
                ? ApiResult<T>.Failure(ApiError.InvalidResponse)
                : ApiResult<T>.Success(value);
        }
        catch (JsonException)
        {
            return ApiResult<T>.Failure(ApiError.InvalidResponse);
        }
    }

    private static ApiError ToError(Exception e) =>
        e is HttpRequestException { StatusCode: HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden }
            ? ApiError.Unauthorized
            : ApiError.Network; 
}
