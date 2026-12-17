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
        FirstName = "Esther",
        LastName = "Herbert",
        Email = "guest@example.com",
        Birthdate = new DateOnly(2000, 12, 20)
    };

    [Fact]
    public async Task CreateBooking_SessionNotStarted_Returns_Unauthorized()
    {
        var api = new FakeApiClient(new BookingsResponse { Id = 1 });
        var service = new BookingsService(api, new Session());
        
        var result = await service.CreateBookingAsync(SampleRequest());
        
        Assert.Equal(ApiError.Unauthorized, result.Error);
        Assert.Null(api.LastUrl); // the API was never called
    }

    [Fact]
    public async Task CreateBooking_SessionExpired_Returns_Unauthorized()
    {
        var api = new FakeApiClient(new BookingsResponse { Id = 1 });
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
        var api = new FakeApiClient(new BookingsResponse { Id = 1 });
        var session = new Session();
        session.Start(DateTime.UtcNow.AddHours(1));
        var service = new BookingsService(api, session);
        
        var result = await service.CreateBookingAsync(SampleRequest());

        Assert.Equal(ApiError.None, result.Error);
        Assert.Equal("bookings", api.LastUrl);
    }
}