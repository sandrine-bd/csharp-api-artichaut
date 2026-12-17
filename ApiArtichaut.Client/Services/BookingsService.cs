using System.Globalization;
using ApiArtichaut.Dtos;
using Newtonsoft.Json;

namespace ApiArtichaut.Client.Services;

public class BookingsService
{
    private readonly IApiClient _api;

    public BookingsService(IApiClient api) => _api = api;
    
    /// <summary>
    /// Gets every booking from the API
    /// </summary>
    public Task<ApiResult<List<BookingsResponse>>> GetAllBookingsAsync() =>
        _api.GetAsync<List<BookingsResponse>>("bookings");

    /// <summary>
    /// Gets the bookings that overlap the period startDate, endDate
    /// </summary>
    public async Task<ApiResult<List<BookingsResponse>>> GetBookingsByGivenPeriod(DateTime startDate, DateTime endDate)
    {
        var result = await GetAllBookingsAsync();
        if (!result.IsSuccess) return result;

        var bookingsInPeriod = result.Value!
            .Where(b => b.StartDate < endDate && b.EndDate > startDate)
            .ToList();

        return ApiResult<List<BookingsResponse>>.Success(bookingsInPeriod);
    }
}