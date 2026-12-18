using System.Diagnostics;
using ApiArtichaut.Client.Dtos;
using ApiArtichaut.Client.Services;
using ApiArtichaut.Dtos;
using System.Globalization;
using System.Text;

namespace ApiArtichaut.ConsoleApp;

class Program
{
    static async Task<int> Main(string[] args)
    {
        Session session = new Session();
        using HttpClient httpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(10), BaseAddress = new Uri("http://localhost:8080/api/") };
        ApiClient apiClient = new ApiClient(httpClient);
        AuthService authService = new AuthService(apiClient, session);
        BookingsService bookingsService = new BookingsService(apiClient, session);
        
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";
        Console.Write("Password: ");
        string password = ReadPassword();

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
                    Console.WriteLine("\nEx. 16/05/2026 - 17/05/2026 ");
                    var (start, end) = ReadPeriod();
                    await PrintRoomsByGivenPeriod(apiClient, bookingsService, start, end);
                    break;
                }
                case 4: 
                    if (!await PrintBookings(bookingsService)) return 1;
                    break;
                case 5:
                {
                    Console.WriteLine("Ex. 16/05/2026 - 17/05/2026 ");
                    var (start, end) = ReadPeriod();
                    await PrintBookingsByGivenPeriod(bookingsService, start, end);
                    break;
                }
                case 6:
                {
                    var (start, end) = ReadPeriod();
                    await CreateBooking(apiClient, bookingsService, login.Value, email, start, end);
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
        
        Console.ResetColor();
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
        ApiResult<List<RoomsResponseDto>> rooms = await apiClient.GetAsync<List<RoomsResponseDto>>("rooms");
        if (rooms.Value is null)
        {
            PrintError(rooms.Error, rooms.Message);
            return false;
        }

        Console.WriteLine("\n --------------------------------------- Rooms ---------------------------------------------");
        foreach (RoomsResponseDto r in rooms.Value)
        {
            Console.WriteLine($"Room {r.Number}; id {r.Id}; type {r.TypeId}; capacity {r.Capacity} people; price {r.Price}€");
        }

        return true;
    }

    // rooms by given period 
    private static async Task<bool> PrintRoomsByGivenPeriod(ApiClient apiClient, BookingsService bookingsService, DateTime startDate, DateTime endDate)
    {
        var roomsService = new RoomsService(apiClient, bookingsService);
        ApiResult<List<RoomsResponseDto>> roomsByPeriod = await roomsService.GetRoomsByGivenPeriod(startDate, endDate);
        
        if (roomsByPeriod.Value is null)
        {
            PrintError(roomsByPeriod.Error, roomsByPeriod.Message);
            return false;
        }
        
        Console.WriteLine($"\n------------------------------ Free rooms for {startDate:dd/MM/yyyy} → {endDate:dd/MM/yyyy} ------------------------------");
        foreach (RoomsResponseDto r in roomsByPeriod.Value)
        {
            Console.WriteLine($"Room {r.Number}; id {r.Id}; type {r.TypeId}; capacity {r.Capacity} people; price {r.Price}€");
        }

        return true;
    }

    // all bookings
    private static async Task<bool> PrintBookings(BookingsService bookingsService)
    {
        ApiResult<List<BookingsResponseDto>> bookings = await bookingsService.GetAllBookingsAsync();
        
        if (bookings.Value is null)
        {
            PrintError(bookings.Error, bookings.Message);
            return false;
        }

        Console.WriteLine("\n -------------------------------- Bookings ------------------------------------------");
        foreach (BookingsResponseDto b in bookings.Value)
        {
            Console.WriteLine($"#{b.Id}; room {b.RoomId}; from/to {b.StartDate:dd/MM/yyyy} → {b.EndDate:dd/MM/yyyy}; status - {b.Status}");
        }
        return true;
    }
    
    // bookings by given period
    private static async Task<bool> PrintBookingsByGivenPeriod(BookingsService bookingsService, DateTime start, DateTime end)
    {
        ApiResult<List<BookingsResponseDto>> bookingsByPeriod = await bookingsService.GetBookingsByGivenPeriod(start, end);
        if (bookingsByPeriod.Value is null)
        {
            PrintError(bookingsByPeriod.Error, bookingsByPeriod.Message);
            return false;
        }
        
        Console.WriteLine("\n -------------------------------- Bookings by period --------------------------------");
        
        foreach (BookingsResponseDto b in bookingsByPeriod.Value)
        {
            Console.WriteLine($"#{b.Id}; room {b.RoomId}; from/to {b.StartDate:dd/MM/yyyy} → {b.EndDate:dd/MM/yyyy}; status - {b.Status}");
        }
        return true;
    }
    
    // create a booking
    private static async Task<bool> CreateBooking(ApiClient apiClient, BookingsService bookingsService, LoginResponseDto user, string email, DateTime start, DateTime end)
    {
        // Show the room types so the user knows which number to type
        if (!await PrintRoomTypes(apiClient)) return false;

        BookingRequestDto request = new BookingRequestDto
        {
            StartDate = DateOnly.FromDateTime(start),
            EndDate = DateOnly.FromDateTime(end),
            RoomTypeId = ReadInt("Room type", 1, 3),
            GuestCount = ReadInt("Guests", 1, 3),
            FirstName = ReadText("First name", user.FirstName),
            LastName = ReadText("Last name", user.LastName),
            Email = ReadText("Email", email),
            Birthdate = DateOnly.FromDateTime(ReadDate("Birthdate")),
        };
        
        ApiResult<BookingsResponseDto> booking = await bookingsService.CreateBookingAsync(request);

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

    // asks for a text; Enter alone keeps the default value
    private static string ReadText(string label, string? defaultValue = "")
    {
        while (true)
        {
            string hint = string.IsNullOrEmpty(defaultValue) ? "" : $" [{defaultValue}]";
            Console.Write($"{label}{hint}: ");
            string? input = Console.ReadLine();
            
            if (input is null) Environment.Exit(0);
            
            string value = input.Trim();
            if (value != "") 
            {
                return value;
            }

            if (!string.IsNullOrEmpty(defaultValue))
            {
                return defaultValue;
            }
            
            Console.WriteLine("This field is required.");
        }
    }

    // asks for a whole number between min and max (both included)
    private static int ReadInt(string label, int min, int max)
    {
        while (true)
        {
            Console.Write($"{label} ({min}-{max}): ");
            string? input = Console.ReadLine();

            // Input closed (Ctrl+D): quit instead of asking forever
            if (input is null) Environment.Exit(0);

            if (int.TryParse(input.Trim(), out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Please enter a number between {min} and {max}.");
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
    
    // reads a password without showing it; Backspace removes the last character
    private static string ReadPassword()
    {
        // Input from a file or a script, not a keyboard: ReadKey would fail, so read the line
        if (Console.IsInputRedirected) return Console.ReadLine() ?? "";

        StringBuilder password = new StringBuilder();
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter) break;

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0) password.Length--;
                continue;
            }

            // Ignore keys that are not characters (arrows, Tab, Escape...)
            if (!char.IsControl(key.KeyChar)) password.Append(key.KeyChar);
        }

        Console.WriteLine();
        return password.ToString();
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
