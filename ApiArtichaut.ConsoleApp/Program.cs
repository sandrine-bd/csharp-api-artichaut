using ApiArtichaut.Client.Dtos;
using ApiArtichaut.Client.Services;
using ApiArtichaut.Dtos;

namespace ApiArtichaut.ConsoleApp;

class Program
{
    static async Task<int> Main(string[] args)
    {
        using HttpClient httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(10), BaseAddress = new Uri("http://localhost:8080/") };
        ApiClient apiClient = new ApiClient(httpClient);
        AuthService authService = new AuthService(apiClient);

        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";
        Console.Write("Password: ");
        string password = Console.ReadLine() ?? "";

        ApiResult<LoginResponseDto> login = await authService.LoginAsync(email, password);
        if (login.Value is null)
        {
            PrintError(login.Error, login.Message);
            return 1;
        }

        Console.WriteLine($"Logged in as {login.Value.Role}");

        // Requires a token: the API client sends it since the login
        ApiResult<List<RoomsResponse>> rooms = await apiClient.GetAsync<List<RoomsResponse>>("api/rooms");
        if (rooms.Value is null)
        {
            PrintError(rooms.Error, rooms.Message);
            return 1;
        }

        Console.WriteLine($"Rooms: {rooms.Value.Count}");
        return 0;
    }

    private static void PrintError(ApiError error, string? message)
    {
        string details = string.IsNullOrWhiteSpace(message) ? "" : $", {message}";
        Console.WriteLine($"API error: {error}{details}");
    }
}
