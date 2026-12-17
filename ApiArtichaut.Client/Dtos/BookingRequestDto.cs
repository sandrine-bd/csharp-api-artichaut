using Newtonsoft.Json;

namespace ApiArtichaut.Client.Dtos;

/// <summary>
/// Booking details sent to the API to create a booking.
/// </summary>
public class BookingRequestDto
{
    [JsonProperty("startDate")]
    public required DateOnly StartDate { get; set; }
    
    [JsonProperty("endDate")]
    public required DateOnly EndDate { get; set; }
    
    [JsonProperty("guestCount")]
    public required int GuestCount { get; set; }
    
    [JsonProperty("roomTypeId")]
    public required int RoomTypeId { get; set; }
    
    [JsonProperty("firstName")]
    public required string FirstName { get; set; }
    
    [JsonProperty("lastName")]
    public required string LastName { get; set; }
    
    [JsonProperty("email")]
    public required string Email { get; set; }
    
    [JsonProperty("birthdate")]
    public required DateOnly Birthdate { get; set; }
}