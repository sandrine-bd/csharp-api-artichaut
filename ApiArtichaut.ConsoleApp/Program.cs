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
        AuthService authService = new AuthService(apiClient);

        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";
        Console.Write("Password: ");
        string password = Console.ReadLine() ?? "";

        // On success, the API client sends the token with every following request
        ApiResult<LoginResponseDto> login = await authService.LoginAsync(email, password);
        if (login.Value is null)
        {
            PrintError(login.Error, login.Message);
            return 1;
        }

        Console.WriteLine($"Logged in as {login.Value.Role}");
        
        Console.Write("\nChoose next action: ");
        Console.Write("\n1. Print room types ");
        Console.Write("\n2. Print all rooms ");
        Console.Write("\n3. Print rooms by given period");
        Console.Write("\n4. Print all bookings");
        Console.Write("\n5. Print bookings by given period");
        Console.Write("\nType number: ");
        string input = Console.ReadLine() ?? "";

        if (!int.TryParse(input, out int choice))
        {
            Console.WriteLine("Please enter a number.");
        }
        
        switch (choice)
        {
            case 1:
                if (!await PrintRoomTypes(apiClient)) return 1;
                break;
            case 2:
                if (!await PrintRooms(apiClient)) return 1;
                break;
            case 3: 
                if (!await PrintRoomsByGivenPeriod(apiClient)) return 1;
                break;
            case 4: 
                if (!await PrintBookings(apiClient)) return 1;
                break;
            case 5: 
                if (!await PrintBookingsByGivenPeriod(apiClient)) return 1;
                break;
        }
        
        return 0;
    }

    private static void PrintError(ApiError error, string? message)
    {
        string details = string.IsNullOrWhiteSpace(message) ? "" : $", {message}";
        Console.WriteLine($"API error: {error}{details}");
    }

    private static async Task <bool> PrintRoomTypes(ApiClient apiClient)
    {
        // all room types
        ApiResult<RoomTypeDto[]> result = await apiClient.GetAsync<RoomTypeDto[]>("room-types");
        if (result.Value is null)
        {
            PrintError(result.Error, result.Message);
            return false;
        }

        Console.WriteLine("\n---------------- Room types ----------------");
        foreach (RoomTypeDto roomTypeDto in result.Value)
        {
            Console.WriteLine($"{roomTypeDto.Id} : {roomTypeDto.Title}");
        }
        return true;
    }

    private static async Task<bool> PrintRooms(ApiClient apiClient)
    {
        // all rooms
        ApiResult<List<RoomsResponse>> rooms = await apiClient.GetAsync<List<RoomsResponse>>("rooms");
        if (rooms.Value is null)
        {
            PrintError(rooms.Error, rooms.Message);
            return false;
        }

        Console.WriteLine("\n \n \n--------------------------------------- Rooms ---------------------------------------------");
        foreach (RoomsResponse r in rooms.Value)
        {
            Console.WriteLine($"Room {r.Number}; id {r.Id}; type {r.TypeId}; capacity {r.Capacity} people; price {r.Price}€");
        }

        return true;
    }

    private static async Task<bool> PrintRoomsByGivenPeriod(ApiClient apiClient)
    {
        // rooms by given period 
        var bookingsService = new BookingsService(apiClient);           
        var roomsService = new RoomsService(apiClient, bookingsService);
        DateTime startDate = new DateTime(2026, 05, 16);   
        DateTime endDate   = new DateTime(2026, 05, 17);
        ApiResult<List<RoomsResponse>> roomsByPeriod = await roomsService.GetRoomsByGivenPeriod(startDate, endDate);
        
        if (roomsByPeriod.Value is null)
        {
            string details = string.IsNullOrWhiteSpace(roomsByPeriod.Message) ? "" : $", {roomsByPeriod.Message}";
            Console.WriteLine($"API error: {roomsByPeriod.Error}{details}");
            return false;
        }
        
        Console.WriteLine($"\n------------------------------ Free rooms for {startDate:dd/MM/yyyy} → {endDate:dd/MM/yyyy} ------------------------------");
        foreach (RoomsResponse r in roomsByPeriod.Value)
        {
            Console.WriteLine($"Room {r.Number}; id {r.Id}; type {r.TypeId}; capacity {r.Capacity} people; price {r.Price}€");
        }

        return true;
    }

    private static async Task<bool> PrintBookings(ApiClient apiClient)
    {
        // all bookings
        var bookingsService = new BookingsService(apiClient);           
        ApiResult<List<BookingsResponse>> bookings = await bookingsService.GetAllBookingsAsync();
        
        if (bookings.Value is null)
        {
            PrintError(bookings.Error, bookings.Message);
            return false;
        }

        Console.WriteLine("\n \n \n -------------------------------- Bookings ------------------------------------------");
        foreach (BookingsResponse b in bookings.Value)
        {
            Console.WriteLine($"#{b.Id}; room {b.RoomId}; from/to {b.StartDate:dd/MM/yyyy} → {b.EndDate:dd/MM/yyyy}; status - {b.Status}");
        }
        return true;
    }
    
    private static async Task<bool> PrintBookingsByGivenPeriod(ApiClient apiClient)
    {
        // bookings by given period
        DateTime start = new DateTime(2026, 05, 16);
        DateTime end = new DateTime(2026, 05, 17);
        var bookingsService = new BookingsService(apiClient);           
        ApiResult<List<BookingsResponse>> bookingsByPeriod = await bookingsService.GetBookingsByGivenPeriod(start, end);
        if (bookingsByPeriod.Value is null)
        {
            PrintError(bookingsByPeriod.Error, bookingsByPeriod.Message);
            return false;
        }
        
        Console.WriteLine("\n -------------------------------- Bookings by period --------------------------------");

        Console.WriteLine("\n---------------- Bookings by period ----------------");
        foreach (BookingsResponse b in bookingsByPeriod.Value)
        {
            Console.WriteLine($"#{b.Id}; room {b.RoomId}; from/to {b.StartDate:dd/MM/yyyy} → {b.EndDate:dd/MM/yyyy}; status - {b.Status}");
        }
        return true;
    }

}
