using ApiArtichaut.Client.Dtos;
using ApiArtichaut.Client.Services;
using ApiArtichaut.Dtos;

namespace ApiArtichaut.ConsoleApp;

class Program
{
    static async Task<int> Main(string[] args)
    {
        using HttpClient httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(10), BaseAddress = new Uri("http://localhost:8080/api/") };
        ApiClient apiClient = new ApiClient(httpClient);
        
        // generate token and replace it in second ""
        string token = Environment.GetEnvironmentVariable("API_TOKEN") ?? "eyJhbGciOiJIUzM4NCJ9.eyJzdWIiOiIyIiwicm9sZSI6IkNMSUVOVCIsImlhdCI6MTc5NzQzNDY1MSwiZXhwIjoxNzk3NTIxMDUxfQ.YBr14ZBfHEcFyR9Ruy5MdskJi3za4yCm-TlIxZlQK-Zf1HAty-r6PwbggmexE2-n";
        apiClient.SetBearerToken(token);

        // all room types
        ApiResult<RoomTypeDto[]> result = await apiClient.GetAsync<RoomTypeDto[]>("room-types");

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
        
        // all rooms
        ApiResult<List<RoomsResponse>> rooms = await apiClient.GetAsync<List<RoomsResponse>>("rooms");
        
        if (rooms.Value is null)
        {
            string details = string.IsNullOrWhiteSpace(rooms.Message) ? "" : $", {rooms.Message}";
            Console.WriteLine($"API error: {rooms.Error}{details}");
            return 1;
        }

        Console.WriteLine("\n---------------- Rooms ----------------");
        foreach (RoomsResponse r in rooms.Value)
        {
            Console.WriteLine($"Room {r.Number}; id {r.Id}; type {r.TypeId}; capacity {r.Capacity} people; price {r.Price}€");
        }

        // all bookings
        var bookingsService = new BookingsService(apiClient);
        ApiResult<List<BookingsResponse>> bookings = await bookingsService.GetAllBookingsAsync();
        
        if (bookings.Value is null)
        {
            string details = string.IsNullOrWhiteSpace(bookings.Message) ? "" : $", {bookings.Message}";
            Console.WriteLine($"API error: {bookings.Error}{details}");
            return 1;
        }

        Console.WriteLine("\n \n \n ---------------- Bookings ----------------");
        foreach (BookingsResponse b in bookings.Value)
        {
            Console.WriteLine($"#{b.Id}; room {b.RoomId}; from/to {b.StartDate:dd/MM/yyyy} → {b.EndDate:dd/MM/yyyy}; status - {b.Status}");
        }
        
        // bookings by given period 
        DateTime start = new DateTime(2026, 05, 16);   
        DateTime end   = new DateTime(2026, 05, 17);
        ApiResult<List<BookingsResponse>> bookingsByPeriod = await bookingsService.GetBookingsByGivenPeriod(start, end);
        
        if (bookingsByPeriod.Value is null)
        {
            string details = string.IsNullOrWhiteSpace(bookingsByPeriod.Message) ? "" : $", {bookingsByPeriod.Message}";
            Console.WriteLine($"API error: {bookingsByPeriod.Error}{details}");
            return 1;
        }
        
        Console.WriteLine("\n \n \n ---------------- Bookings by period ----------------");
        foreach (BookingsResponse b in bookingsByPeriod.Value)
        {
            Console.WriteLine($"#{b.Id}; room {b.RoomId}; from/to {b.StartDate:dd/MM/yyyy} → {b.EndDate:dd/MM/yyyy}; status - {b.Status}");
        }
        
        
        return 0;
        
    }
}