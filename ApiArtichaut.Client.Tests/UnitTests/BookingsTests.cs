using ApiArtichaut.Client.Dtos;
using ApiArtichaut.Client.Services;
using ApiArtichaut.Client.Tests.Fakes;
using ApiArtichaut.Dtos;

namespace ApiArtichaut.Client.Tests.UnitTests;

public class BookingsTests
{
    private static BookingRequestDto SampleRequest() => new()
    {
        StartDate = new DateOnly(2026, 12, 20),
        EndDate = new DateOnly(2026, 12, 22),
        GuestCount = 3,
        RoomTypeId = 2,
        FirstName = "FirstName",
        LastName = "LastName",
        Email = "email@example.com",
        Birthdate = new DateOnly(2000, 12, 20)
    };
    
    // Service with a session valid for one hour, so only the request is checked
    private static BookingsService CreateActiveService(FakeApiClient api)
    {
        var session = new Session();
        session.Start(DateTime.UtcNow.AddHours(1));
        return new BookingsService(api, session);
    }

    [Fact]
    public async Task CreateBooking_SessionNotStarted_Returns_Unauthorized()
    {
        var api = new FakeApiClient(new BookingsResponseDto { Id = 1 });
        var service = new BookingsService(api, new Session());
        
        var result = await service.CreateBookingAsync(SampleRequest());
        
        Assert.Equal(ApiError.Unauthorized, result.Error);
        Assert.Null(api.LastUrl); // the API was never called
    }

    [Fact]
    public async Task CreateBooking_SessionExpired_Returns_Unauthorized()
    {
        var api = new FakeApiClient(new BookingsResponseDto { Id = 1 });
        var session = new Session();
        session.Start(DateTime.UtcNow.AddMinutes(-1));
        var service = new BookingsService(api, session);
        
        var result = await service.CreateBookingAsync(SampleRequest());
        
        Assert.Equal(ApiError.Unauthorized, result.Error);
        Assert.Null(api.LastUrl);
    }
    
    [Fact]
    public async Task CreateBooking_SessionActive_Calls_Bookings_Url()
    {
        var api = new FakeApiClient(new BookingsResponseDto { Id = 1 });
        var service = CreateActiveService(api);
        
        var result = await service.CreateBookingAsync(SampleRequest());
        
        Assert.Equal(ApiError.None, result.Error);
        Assert.Equal("bookings", api.LastUrl);
    }

    [Fact]
    public async Task CreateBooking_EmptyFirstName_Returns_BadRequest()
    {
        var api = new FakeApiClient(new BookingsResponseDto { Id = 1 });
        var service = CreateActiveService(api);

        var request = SampleRequest();
        request.FirstName = "";
        
        var result = await service.CreateBookingAsync(request);
        
        Assert.Equal(ApiError.BadRequest, result.Error);
        Assert.Null(api.LastUrl);
    }
    
    [Fact]
    public async Task CreateBooking_EmailWithoutAt_Returns_BadRequest()
    {
        var api = new FakeApiClient(new BookingsResponseDto { Id = 1 });
        var service = CreateActiveService(api);

        var request = SampleRequest();
        request.Email = "email.example.com";
        
        var result = await service.CreateBookingAsync(request);
        
        Assert.Equal(ApiError.BadRequest, result.Error);
        Assert.Null(api.LastUrl);
    }
    
    [Fact]
    public async Task CreateBooking_BirthdateToday_Returns_BadRequest()
    {
        var api = new FakeApiClient(new BookingsResponseDto { Id = 1 });
        var service = CreateActiveService(api);

        var request = SampleRequest();
        request.Birthdate = DateOnly.FromDateTime(DateTime.Today);
        
        var result = await service.CreateBookingAsync(request);
        
        Assert.Equal(ApiError.BadRequest, result.Error);
        Assert.Null(api.LastUrl);
    }
    
    [Fact]
    public async Task CreateBooking_InvalidRoomType_Returns_BadRequest()
    {
        var api = new FakeApiClient(new BookingsResponseDto { Id = 1 });
        var service = CreateActiveService(api);

        var request = SampleRequest();
        request.RoomTypeId = 0;
        
        var result = await service.CreateBookingAsync(request);
        
        Assert.Equal(ApiError.BadRequest, result.Error);
        Assert.Null(api.LastUrl);
    }

    // 16/05/2026 → 18/05/2026
    private static readonly DateOnly Start = new(2026, 5, 16);
    private static readonly DateOnly End   = new(2026, 5, 18);

    private static List<BookingsResponseDto> SampleBookings() =>
    [
        new() { Id = 1, RoomId = 1, StartDate = new DateOnly(2026, 5, 10), EndDate = new DateOnly(2026, 5, 12), Status = BookingStatus.Completed }, // before → excluded
        new() { Id = 2, RoomId = 2, StartDate = new DateOnly(2026, 5, 15), EndDate = new DateOnly(2026, 5, 17), Status = BookingStatus.Confirmed }, // overlaps start → included
        new() { Id = 3, RoomId = 3, StartDate = new DateOnly(2026, 5, 17), EndDate = new DateOnly(2026, 5, 20), Status = BookingStatus.Confirmed }, // overlaps end → included
        new() { Id = 4, RoomId = 4, StartDate = new DateOnly(2026, 5, 14), EndDate = new DateOnly(2026, 5, 16), Status = BookingStatus.Confirmed }, // checks out on start day → excluded
        new() { Id = 5, RoomId = 5, StartDate = new DateOnly(2026, 5, 18), EndDate = new DateOnly(2026, 5, 20), Status = BookingStatus.Pending },   // checks in on end day → excluded
        new() { Id = 6, RoomId = 6, StartDate = new DateOnly(2026, 5, 10), EndDate = new DateOnly(2026, 5, 25), Status = BookingStatus.Confirmed }  // covers whole period → included
    ];

    [Fact]
    public async Task GetAllBookings_Returns_All_Bookings_And_Calls_Bookings_Url()
    {
        var api = new FakeApiClient(SampleBookings());
        var service = new BookingsService(api, new Session());
        var result = await service.GetAllBookingsAsync();

        Assert.Equal(6, result.Value!.Count);
        Assert.Equal("bookings", api.LastUrl);
    }

    [Fact]
    public async Task GetBookingsByGivenPeriod_Returns_Only_Overlapping_Bookings()
    {
        var service = new BookingsService(new FakeApiClient(SampleBookings()), new Session());
        var result = await service.GetBookingsByGivenPeriod(Start, End);

        var ids = result.Value!.Select(b => b.Id).OrderBy(id => id);
        Assert.Equal([2, 3, 6], ids);
    }

    [Fact]
    public async Task GetBookingsByGivenPeriod_Booking_Touching_Edges_Is_Not_Included()
    {
        var service = new BookingsService(new FakeApiClient(SampleBookings()), new Session());
        var result = await service.GetBookingsByGivenPeriod(Start, End);

        Assert.DoesNotContain(result.Value!, b => b.Id == 4);   // ends on start day
        Assert.DoesNotContain(result.Value!, b => b.Id == 5);   // starts on end day
    }

    [Fact]
    public async Task GetBookingsByGivenPeriod_No_Bookings_Returns_Empty_List()
    {
        var service = new BookingsService(new FakeApiClient(new List<BookingsResponseDto>()), new Session());
        var result = await service.GetBookingsByGivenPeriod(Start, End);

        Assert.NotNull(result.Value);
        Assert.Empty(result.Value!);
    }

    [Fact]
    public async Task GetBookingsByGivenPeriod_Network_Error_Is_Passed_Up()
    {
        var service = new BookingsService(new FakeApiClient(null, ApiError.Network), new Session());
        var result = await service.GetBookingsByGivenPeriod(Start, End);

        Assert.Null(result.Value);
        Assert.Equal(ApiError.Network, result.Error);
    }

    [Fact]
    public async Task GetBookingsByGivenPeriod_EndBeforeStart_Returns_InvalidPeriod()
    {
        var service = new BookingsService(new FakeApiClient(SampleBookings()), new Session());
        var result = await service.GetBookingsByGivenPeriod(End, Start);   // swapped on purpose

        Assert.Null(result.Value);
        Assert.Equal(ApiError.InvalidPeriod, result.Error);
    }
}