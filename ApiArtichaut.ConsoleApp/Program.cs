using System.Diagnostics;
using ApiArtichaut.Client.Dtos;
using ApiArtichaut.Client.Services;
using ApiArtichaut.Dtos;
using System.Globalization;

namespace ApiArtichaut.ConsoleApp;

class Program
{
    static async Task<int> Main(string[] args)
    {
        using HttpClient httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(10), BaseAddress = new Uri("http://localhost:8080/api/") };
        ApiClient apiClient = new ApiClient(httpClient);
        AuthService authService = new AuthService(apiClient);

        Console.ForegroundColor = ConsoleColor.Blue;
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
        
        bool running = true;
        while (running)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("\nChoose next action: ");
            Console.Write("\n0. Quit ");
            Console.Write("\n1. Print room types ");
            Console.Write("\n2. Print all rooms ");
            Console.Write("\n3. Print rooms by given period");
            Console.Write("\n4. Print all bookings");
            Console.Write("\n5. Print bookings by given period");
            Console.Write("\n6. Create a booking");
            Console.Write("\n7. Run unit tests");
            Console.Write("\nType number: ");
            string? input = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Green;

            // Input closed (Ctrl+D): quit instead of asking forever
            if (input is null) break;

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Please enter a number.");
                continue;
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
                {
                    Console.WriteLine("Ex. 16/05/2026 - 17/05/2026 ");
                    var (start, end) = ReadPeriod();
                    await PrintRoomsByGivenPeriod(apiClient, start, end);
                    break;
                }
                case 4: 
                    if (!await PrintBookings(apiClient)) return 1;
                    break;
                case 5:
                {
                    Console.WriteLine("Ex. 16/05/2026 - 17/05/2026 ");
                    var (start, end) = ReadPeriod();
                    await PrintBookingsByGivenPeriod(apiClient, start, end);
                    break;
                }
                case 6:
                {
                    var (start, end) = ReadPeriod();
                    await CreateBooking(apiClient, email, start, end);
                    break;
                }
                case 7:
                    Console.ForegroundColor = ConsoleColor.White;
                    await RunUnitTests();
                    break;
                case 0:
                    running = false;            
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
        
        return 0;
    }

    private static void PrintError(ApiError error, string? message)
    {
        string details = string.IsNullOrWhiteSpace(message) ? "" : $", {message}";
        Console.WriteLine($"API error: {error}{details}");
    }
    
    // all room types
    private static async Task <bool> PrintRoomTypes(ApiClient apiClient)
    {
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

    // all rooms
    private static async Task<bool> PrintRooms(ApiClient apiClient)
    {
        ApiResult<List<RoomsResponse>> rooms = await apiClient.GetAsync<List<RoomsResponse>>("rooms");
        if (rooms.Value is null)
        {
            PrintError(rooms.Error, rooms.Message);
            return false;
        }

        Console.WriteLine("\n --------------------------------------- Rooms ---------------------------------------------");
        foreach (RoomsResponse r in rooms.Value)
        {
            Console.WriteLine($"Room {r.Number}; id {r.Id}; type {r.TypeId}; capacity {r.Capacity} people; price {r.Price}€");
        }

        return true;
    }

    // rooms by given period 
    private static async Task<bool> PrintRoomsByGivenPeriod(ApiClient apiClient, DateTime startDate, DateTime endDate)
    {
        var bookingsService = new BookingsService(apiClient);           
        var roomsService = new RoomsService(apiClient, bookingsService);
        // DateTime startDate = new DateTime(2026, 05, 16);   
        // DateTime endDate   = new DateTime(2026, 05, 17);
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

    // all bookings
    private static async Task<bool> PrintBookings(ApiClient apiClient)
    {
        var bookingsService = new BookingsService(apiClient);           
        ApiResult<List<BookingsResponse>> bookings = await bookingsService.GetAllBookingsAsync();
        
        if (bookings.Value is null)
        {
            PrintError(bookings.Error, bookings.Message);
            return false;
        }

        Console.WriteLine("\n -------------------------------- Bookings ------------------------------------------");
        foreach (BookingsResponse b in bookings.Value)
        {
            Console.WriteLine($"#{b.Id}; room {b.RoomId}; from/to {b.StartDate:dd/MM/yyyy} → {b.EndDate:dd/MM/yyyy}; status - {b.Status}");
        }
        return true;
    }
    
    // bookings by given period
    private static async Task<bool> PrintBookingsByGivenPeriod(ApiClient apiClient,  DateTime start, DateTime end)
    {
        // DateTime start = new DateTime(2026, 05, 16);
        // DateTime end = new DateTime(2026, 05, 17);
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
    
    // create a booking
    private static async Task<bool> CreateBooking(ApiClient apiClient, string email, DateTime start, DateTime end)
    {
        var bookingsService = new BookingsService(apiClient);

        BookingRequestDto request = new BookingRequestDto
        {
            StartDate = DateOnly.FromDateTime(start),
            EndDate = DateOnly.FromDateTime(end),
            GuestCount = 2,
            RoomTypeId = 1,
            FirstName = "Sandrine",
            LastName = "Barrucand",
            Email = email,
            Birthdate = new DateOnly(1990, 1, 1)
        };
        
        ApiResult<BookingsResponse> booking = await bookingsService.CreateBookingAsync(request);

        if (booking.Value is null)
        {
            PrintError(booking.Error, booking.Message);
            return false;
        }
        
        Console.WriteLine($"Booking #{booking.Value.Id}; room: {booking.Value.RoomId}; price: {booking.Value.Price}€; status: {booking.Value.Status}");
        return true;
    }
    
    // transform string in date format
    private static DateTime ReadDate(string label)
    {
        string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "yyyy, MM, dd", "yyyy, M, d", "yyyy-MM-dd" };

        while (true)
        {
            Console.Write($"{label} (dd/MM/yyyy): ");
            string? input = Console.ReadLine();

            // Input closed (Ctrl+D): quit instead of asking forever
            if (input is null) Environment.Exit(0);

            if (DateTime.TryParseExact(input.Trim(), formats, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date))
            {
                return date;
            }

            Console.WriteLine("Invalid date, try again (example: 16/05/2026).");
        }
    }

    // asks for start and end, and makes sure end is after start
    private static (DateTime Start, DateTime End) ReadPeriod()
    {
        while (true)
        {
            DateTime start = ReadDate("Start date");
            DateTime end = ReadDate("End date");

            if (end > start) return (start, end);

            Console.WriteLine("End date must be after start date.");
        }
    }
    
    // unit tests
    private static async Task RunUnitTests()
    {
        // solution folder
        string testsDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../ApiArtichaut.Client.Tests"));

        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string dotnet = Path.Combine(home, ".dotnet", "dotnet");
        if (!File.Exists(dotnet)) dotnet = "dotnet";

        Console.WriteLine("\n---------------- Running unit tests ----------------");

        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = dotnet,
            Arguments = "test --nologo --verbosity minimal",
            WorkingDirectory = testsDir
        })!;
        await process.WaitForExitAsync();

        Console.WriteLine(process.ExitCode == 0 ? "All tests passed" : "Tests failed or could not run");
    }

}
