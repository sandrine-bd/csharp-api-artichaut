using ApiArtichaut.Client.Services;
using ApiArtichaut.Client.Tests.Fakes;
using ApiArtichaut.Dtos;

namespace ApiArtichaut.Client.Tests.UnitTests;

public class BookingsTests
{
    // 16/05/2026 → 18/05/2026
    private static readonly DateTime Start = new(2026, 5, 16);
    private static readonly DateTime End   = new(2026, 5, 18);

    private static List<BookingsResponse> SampleBookings() =>
    [
        new() { Id = 1, RoomId = 1, StartDate = new DateTime(2026, 5, 10), EndDate = new DateTime(2026, 5, 12), Status = "COMPLETED" }, // before → excluded
        new() { Id = 2, RoomId = 2, StartDate = new DateTime(2026, 5, 15), EndDate = new DateTime(2026, 5, 17), Status = "CONFIRMED" }, // overlaps start → included
        new() { Id = 3, RoomId = 3, StartDate = new DateTime(2026, 5, 17), EndDate = new DateTime(2026, 5, 20), Status = "CONFIRMED" }, // overlaps end → included
        new() { Id = 4, RoomId = 4, StartDate = new DateTime(2026, 5, 14), EndDate = new DateTime(2026, 5, 16), Status = "CONFIRMED" }, // checks out on start day → excluded
        new() { Id = 5, RoomId = 5, StartDate = new DateTime(2026, 5, 18), EndDate = new DateTime(2026, 5, 20), Status = "PENDING" },   // checks in on end day → excluded
        new() { Id = 6, RoomId = 6, StartDate = new DateTime(2026, 5, 10), EndDate = new DateTime(2026, 5, 25), Status = "CONFIRMED" }  // covers whole period → included
    ];

    [Fact]
    public async Task GetAllBookings_Returns_All_Bookings_And_Calls_Bookings_Url()
    {
        var api = new FakeApiClient(SampleBookings());
        var service = new BookingsService(api);
        var result = await service.GetAllBookingsAsync();

        Assert.Equal(6, result.Value!.Count);
        Assert.Equal("bookings", api.LastUrl);
    }

    [Fact]
    public async Task GetBookingsByGivenPeriod_Returns_Only_Overlapping_Bookings()
    {
        var service = new BookingsService(new FakeApiClient(SampleBookings()));
        var result = await service.GetBookingsByGivenPeriod(Start, End);

        var ids = result.Value!.Select(b => b.Id).OrderBy(id => id);
        Assert.Equal([2, 3, 6], ids);
    }

    [Fact]
    public async Task GetBookingsByGivenPeriod_Booking_Touching_Edges_Is_Not_Included()
    {
        var service = new BookingsService(new FakeApiClient(SampleBookings()));
        var result = await service.GetBookingsByGivenPeriod(Start, End);

        Assert.DoesNotContain(result.Value!, b => b.Id == 4);   // ends on start day
        Assert.DoesNotContain(result.Value!, b => b.Id == 5);   // starts on end day
    }

    [Fact]
    public async Task GetBookingsByGivenPeriod_No_Bookings_Returns_Empty_List()
    {
        var service = new BookingsService(new FakeApiClient(new List<BookingsResponse>()));
        var result = await service.GetBookingsByGivenPeriod(Start, End);

        Assert.NotNull(result.Value);
        Assert.Empty(result.Value!);
    }

    [Fact]
    public async Task GetBookingsByGivenPeriod_Network_Error_Is_Passed_Up()
    {
        var service = new BookingsService(new FakeApiClient(null, ApiError.Network));
        var result = await service.GetBookingsByGivenPeriod(Start, End);

        Assert.Null(result.Value);
        Assert.Equal(ApiError.Network, result.Error);
    }

    [Fact]
    public async Task GetBookingsByGivenPeriod_EndBeforeStart_Returns_InvalidPeriod()
    {
        var service = new BookingsService(new FakeApiClient(SampleBookings()));
        var result = await service.GetBookingsByGivenPeriod(End, Start);   // swapped on purpose

        Assert.Null(result.Value);
        Assert.Equal(ApiError.InvalidPeriod, result.Error);
    }
}