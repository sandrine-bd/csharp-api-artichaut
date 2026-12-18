using System.Globalization;
using ApiArtichaut.Client.Dtos;
using ApiArtichaut.Dtos;
using Newtonsoft.Json;

namespace ApiArtichaut.Client.Services;

public class BookingsService
{
    private readonly IApiClient _api;
    private readonly Session _session;

    public BookingsService(IApiClient api, Session session)
    {
        _api = api;
        _session = session;
    }
    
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
        if (endDate <= startDate)
            return ApiResult<List<BookingsResponse>>.Failure(ApiError.InvalidPeriod, "Start date must be before end date");
        
        var result = await GetAllBookingsAsync();
        if (!result.IsSuccess) return result;

        var bookingsInPeriod = result.Value!
            .Where(b => b.StartDate < endDate && b.EndDate > startDate)
            .ToList();

        return ApiResult<List<BookingsResponse>>.Success(bookingsInPeriod);
    }

    /// <summary>
    /// Creates a booking. The dates and the number of guests are checked before calling the API.
    /// </summary>
    public async Task<ApiResult<BookingsResponse>> CreateBookingAsync(BookingRequestDto request)
    {
        if (!_session.IsActive)
        {
            return ApiResult<BookingsResponse>.Failure(ApiError.Unauthorized, "Session expired, please log in again.");
        }
        
        if (request.EndDate <= request.StartDate)
        {
            return ApiResult<BookingsResponse>.Failure(ApiError.InvalidPeriod, "Start date must be before end date");
        }

        if (request.GuestCount < 1 || request.GuestCount > 3)
        {
            return ApiResult<BookingsResponse>.Failure(ApiError.BadRequest,
                "Number of guests must be between 1 and 3");
        }

        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
        {
            return ApiResult<BookingsResponse>.Failure(ApiError.BadRequest, "First name and last name must be provided");
        }

        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
        {
            return ApiResult<BookingsResponse>.Failure(ApiError.BadRequest, "Invalid email address");
        }

        if (request.Birthdate >= DateOnly.FromDateTime(DateTime.Today))
        {
            return ApiResult<BookingsResponse>.Failure(ApiError.BadRequest, "Birthdate must be in the past");
        }

        if (request.RoomTypeId <= 0)
        {
            return ApiResult<BookingsResponse>.Failure(ApiError.BadRequest, "Invalid room type");
        }

        ApiResult<BookingsResponse> result = await _api.PostAsync<BookingsResponse>("bookings", request);
        return result;
    }
}