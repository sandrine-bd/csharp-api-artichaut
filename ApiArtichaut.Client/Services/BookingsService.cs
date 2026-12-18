using System.Globalization;
using ApiArtichaut.Client.Dtos;
using ApiArtichaut.Dtos;
using Newtonsoft.Json;

namespace ApiArtichaut.Client.Services;

public class BookingsService
{
    // belongs to object
    private readonly IApiClient _api;
    private readonly Session _session;

    public BookingsService(IApiClient api, Session session)
    {
        // copy the parameter into the field
        _api = api;
        _session = session;
    }
    
    /// <summary>
    /// Gets every booking from the API
    /// </summary>
    public Task<ApiResult<List<BookingsResponseDto>>> GetAllBookingsAsync() =>
        _api.GetAsync<List<BookingsResponseDto>>("bookings");

    
    /// <summary>
    /// Gets the bookings that overlap the period startDate, endDate
    /// </summary>
    public async Task<ApiResult<List<BookingsResponseDto>>> GetBookingsByGivenPeriod(DateOnly startDate, DateOnly endDate)
    {
        if (endDate <= startDate)
            return ApiResult<List<BookingsResponseDto>>.Failure(ApiError.InvalidPeriod, "Start date must be before end date");
        
        var result = await GetAllBookingsAsync();
        if (!result.IsSuccess) return result;

        var bookingsInPeriod = result.Value!
            .Where(b => b.StartDate < endDate && b.EndDate > startDate)
            .ToList();

        return ApiResult<List<BookingsResponseDto>>.Success(bookingsInPeriod);
    }

    /// <summary>
    /// Creates a booking. The dates and the number of guests are checked before calling the API.
    /// </summary>
    public async Task<ApiResult<BookingsResponseDto>> CreateBookingAsync(BookingRequestDto request)
    {
        if (!_session.IsActive)
        {
            return ApiResult<BookingsResponseDto>.Failure(ApiError.Unauthorized, "Session expired, please log in again.");
        }
        
        if (request.EndDate <= request.StartDate)
        {
            return ApiResult<BookingsResponseDto>.Failure(ApiError.InvalidPeriod, "Start date must be before end date");
        }

        if (request.GuestCount < 1 || request.GuestCount > 3)
        {
            return ApiResult<BookingsResponseDto>.Failure(ApiError.BadRequest,
                "Number of guests must be between 1 and 3");
        }

        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName))
        {
            return ApiResult<BookingsResponseDto>.Failure(ApiError.BadRequest, "First name and last name must be provided");
        }

        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
        {
            return ApiResult<BookingsResponseDto>.Failure(ApiError.BadRequest, "Invalid email address");
        }

        if (request.Birthdate >= DateOnly.FromDateTime(DateTime.Today))
        {
            return ApiResult<BookingsResponseDto>.Failure(ApiError.BadRequest, "Birthdate must be in the past");
        }

        if (request.RoomTypeId <= 0)
        {
            return ApiResult<BookingsResponseDto>.Failure(ApiError.BadRequest, "Invalid room type");
        }

        ApiResult<BookingsResponseDto> result = await _api.PostAsync<BookingsResponseDto>("bookings", request);
        return result;
    }
}