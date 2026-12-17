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
    public Task<ApiResult<List<RoomsResponse>>> GetAllRoomsAsync() =>
        _api.GetAsync<List<RoomsResponse>>("rooms");

    /// <summary>
    /// Gets the rooms that are free for the whole period startDate, endDate
    /// </summary>
    public async Task<ApiResult<List<RoomsResponse>>> GetRoomsByGivenPeriod(DateTime startDate, DateTime endDate)
    {
        // reject periods where end date earlier than the start date 
        if (endDate <= startDate)
            return ApiResult<List<RoomsResponse>>.Failure(ApiError.InvalidPeriod);
        
        // all rooms
        var roomsResult = await GetAllRoomsAsync();
        if (!roomsResult.IsSuccess) return roomsResult;

        // bookings that overlap the period
        var bookingsResult = await _bookings.GetBookingsByGivenPeriod(startDate, endDate);
        if (!bookingsResult.IsSuccess)
            return ApiResult<List<RoomsResponse>>.Failure(bookingsResult.Error, bookingsResult.Message);

        // ids of rooms already taken in that period
        var bookedRoomIds = bookingsResult.Value!
            .Where(b => b.Status != "CANCELLED")
            .Select(b => b.RoomId)
            .ToHashSet();

        // keep rooms that are in service and not booked
        var freeRooms = roomsResult.Value!
            .Where(r => r.Available && !bookedRoomIds.Contains(r.Id))
            .ToList();

        return ApiResult<List<RoomsResponse>>.Success(freeRooms);
    }
}