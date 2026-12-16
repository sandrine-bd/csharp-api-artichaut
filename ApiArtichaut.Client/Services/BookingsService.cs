using System.Globalization;
using ApiArtichaut.Dtos;
using Newtonsoft.Json;

namespace ApiArtichaut.Client.Services;

public class BookingsService
{
    // replace later with shared url
    private static readonly HttpClient sharedClient = new()
    {
        BaseAddress = new Uri("http://localhost:8080/"),
        Timeout = TimeSpan.FromSeconds(10)
    };
    
    public async Task<BookingsResponse?> GetBookingsByGivenPeriod(double startDate, double endDate)
    {
        string start = startDate.ToString(CultureInfo.InvariantCulture);
        string end = endDate.ToString(CultureInfo.InvariantCulture);

        using HttpResponseMessage response = await sharedClient.GetAsync($"");

        response.EnsureSuccessStatusCode();

        string jsonResponse = await response.Content.ReadAsStringAsync();

        return JsonConvert.DeserializeObject<BookingsResponse>(jsonResponse);
    }
}