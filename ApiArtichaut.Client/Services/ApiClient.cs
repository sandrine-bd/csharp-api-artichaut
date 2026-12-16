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
            using HttpResponseMessage response = await _httpClient.GetAsync(url);
            string json = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<T>.Failure(ToApiError(response.StatusCode), json);
            }
            
            return Deserialize<T>(json);
        }
        // Convert exceptions into error codes
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            // No network or timeout
            return ApiResult<T>.Failure(ApiError.Network);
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
            string json = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<TResponse>.Failure(ToApiError(response.StatusCode), json);
            }

            return Deserialize<TResponse>(json);
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            // No network or timeout
            return ApiResult<TResponse>.Failure(ApiError.Network);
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

    private static ApiError ToApiError(HttpStatusCode status) => status switch
    {
        HttpStatusCode.BadRequest => ApiError.BadRequest,
        HttpStatusCode.Unauthorized => ApiError.Unauthorized,
        HttpStatusCode.Forbidden => ApiError.Forbidden,
        HttpStatusCode.NotFound => ApiError.NotFound,
        HttpStatusCode.Conflict => ApiError.Conflict,
        >= HttpStatusCode.InternalServerError => ApiError.ServerError, // covers code 500 and above
        _ => ApiError.Unknown
    };
}
