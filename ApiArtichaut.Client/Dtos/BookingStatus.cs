using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ApiArtichaut.Dtos;

/// <summary>
/// Status of a booking, as sent by the API ("PENDING", "CONFIRMED"...).
/// </summary>
[JsonConverter(typeof(StringEnumConverter))]
public enum BookingStatus
{
    Pending,
    Confirmed,
    Cancelled,
    Completed
}
