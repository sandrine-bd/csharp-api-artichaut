using ApiArtichaut.Client.Dtos;
using ApiArtichaut.Client.Services;

namespace ApiArtichaut.ConsoleApp;

class Program
{
    static async Task<int> Main(string[] args)
    {
        using HttpClient httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(10), BaseAddress = new Uri("http://localhost:8080/api/") };
        ApiClient apiClient = new ApiClient(httpClient);

        ApiResult<RoomTypeDto[]> result = await apiClient.GetAsync<RoomTypeDto[]>("api/room-types");

        if (result.Value is null)
        {
            string details = string.IsNullOrWhiteSpace(result.Message) ? "" : $", {result.Message}";
            Console.WriteLine($"API error: {result.Error}{details}");
            return 1;
        }

        foreach (RoomTypeDto roomTypeDto in result.Value)
        {
            Console.WriteLine($"{roomTypeDto.Id} : {roomTypeDto.Title}");
        }
        return 0;
    }
}