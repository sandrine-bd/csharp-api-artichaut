using System.Globalization;
using ApiArtichaut.Dtos;
using Newtonsoft.Json;

namespace ApiArtichaut.Client.Services;

public class RoomsService
{
    private readonly IApiClient _api;
    
    private readonly BookingsService _bookings;

    public RoomsService(IApiClient api, BookingsService bookings)
    {
        _api = api;
        _bookings = bookings;
    }
    
    // <summary>
    // Gets every room from the API
    // </summary>
    public Task<ApiResult<List<RoomsResponseDto>>> GetAllRoomsAsync() =>
        _api.GetAsync<List<RoomsResponseDto>>("rooms");

    /// <summary>
    /// Gets the rooms that are free for the whole period startDate, endDate
    /// </summary>
    public async Task<ApiResult<List<RoomsResponseDto>>> GetRoomsByGivenPeriod(DateOnly startDate, DateOnly endDate)
    {
        // reject periods where end date earlier than the start date 
        if (endDate <= startDate)
            return ApiResult<List<RoomsResponseDto>>.Failure(ApiError.InvalidPeriod);
        
        // all rooms
        var roomsResult = await GetAllRoomsAsync();
        if (!roomsResult.IsSuccess) return roomsResult;

        // bookings that overlap the period
        var bookingsResult = await _bookings.GetBookingsByGivenPeriod(startDate, endDate);
        if (!bookingsResult.IsSuccess)
            return ApiResult<List<RoomsResponseDto>>.Failure(bookingsResult.Error, bookingsResult.Message);

        // ids of rooms already taken in that period
        var bookedRoomIds = bookingsResult.Value!
            .Where(b => b.Status != BookingStatus.Cancelled)
            .Select(b => b.RoomId)
            .ToHashSet(); // list of unique int values

        // keep rooms that are in service and not booked
        var freeRooms = roomsResult.Value!
            .Where(r => r.Available && !bookedRoomIds.Contains(r.Id))
            .ToList();

        return ApiResult<List<RoomsResponseDto>>.Success(freeRooms);
    }
}