using ApiArtichaut.Client.Services;
using ApiArtichaut.Client.Tests.Fakes;
using ApiArtichaut.Dtos;
using Newtonsoft.Json;

namespace ApiArtichaut.Client.Tests.UnitTests;

public class RoomsTests
{
    private static List<RoomsResponseDto> SampleRooms() =>
    [
        new() { Id = 1, Number = 101, Capacity = 2, Price = 70, Available = true },
        new() { Id = 2, Number = 102, Capacity = 2, Price = 70, Available = true },
        new() { Id = 7, Number = 103, Capacity = 2, Price = 70, Available = false }
    ];
    // Room 1 is booked 16/05 → 17/05
    private static List<BookingsResponseDto> SampleBookings() =>
    [
        new() { Id = 6, RoomId = 1, StartDate = new DateOnly(2026, 5, 16), EndDate = new DateOnly(2026, 5, 17), Status = BookingStatus.Confirmed }
    ];

    private static RoomsService CreateService(FakeApiClient roomsApi, FakeApiClient bookingsApi) =>
        new(roomsApi, new BookingsService(bookingsApi, new Session()));
    
    [Fact]
    public async Task GetAllRooms_Returns_All_Rooms_And_Calls_Rooms_Url()
    {
        var roomsApi = new FakeApiClient(SampleRooms());
        var service = CreateService(roomsApi, new FakeApiClient(null));
        var result = await service.GetAllRoomsAsync();

        Assert.Equal(3, result.Value!.Count);
        Assert.Equal("rooms", roomsApi.LastUrl);
    }

    [Fact]
    public async Task GetRoomsByGivenPeriod_Excludes_Booked_And_Unavailable_Rooms()
    {
        var service = CreateService(new FakeApiClient(SampleRooms()), new FakeApiClient(SampleBookings()));
        var result = await service.GetRoomsByGivenPeriod(new DateOnly(2026, 5, 16), new DateOnly(2026, 5, 17));
        var room = Assert.Single(result.Value!);   // 101 booked, 103 unavailable
        
        Assert.Equal(102, room.Number);
    }

    [Fact]
    public async Task GetRoomsByGivenPeriod()
    {
        var failing = new FakeApiClient(null, ApiError.Network);
        var service = CreateService(failing, failing);
        var result = await service.GetRoomsByGivenPeriod(new DateOnly(2026, 5, 16), new DateOnly(2026, 5, 17));

        Assert.Null(result.Value);
        Assert.Equal(ApiError.Network, result.Error);
    }

    [Fact]
    public async Task GetRoomsByGivenPeriod_EndBeforeStart_Returns_InvalidPeriod()
    {
        var service = CreateService(new FakeApiClient(SampleRooms()), new FakeApiClient(SampleBookings()));
        var result = await service.GetRoomsByGivenPeriod(new DateOnly(2026, 5, 16), new DateOnly(2026, 5, 14));

        Assert.Null(result.Value);
        Assert.Equal(ApiError.InvalidPeriod, result.Error);
    }
    
    
}