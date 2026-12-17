using ApiArtichaut.Client.Dtos;

namespace ApiArtichaut.Client.Services;

/// <summary>
/// Handles authentication with the API.
/// </summary>
public class AuthService
{
    private readonly IApiClient _apiClient;
    private readonly Session _session;
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(24);

    public AuthService(IApiClient apiClient, Session session)
    {
        _apiClient = apiClient;
        _session = session;
    }

    /// <summary>
    /// Logs in and, on success, sends the token with every following request.
    /// </summary>
    public async Task<ApiResult<LoginResponseDto>> LoginAsync(string email, string password)
    {
        string url = "auth/login";
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return ApiResult<LoginResponseDto>.Failure(ApiError.BadRequest, "Email or password missing");
        }

        LoginRequestDto request = new LoginRequestDto
        {
            Email = email,
            Password = password
        };

        DateTime loginTime = DateTime.UtcNow;
        
        ApiResult<LoginResponseDto> result = await _apiClient.PostAsync<LoginResponseDto>(url, request);

        if (!result.IsSuccess) return result;

        string? token = result.Value?.Token;
        // Token missing in the response
        if (string.IsNullOrWhiteSpace(token))
        {
            return ApiResult<LoginResponseDto>.Failure(ApiError.InvalidResponse);
        }

        _apiClient.SetBearerToken(token);
        _session.Start(loginTime + TokenLifetime);
        return result;
    }
}