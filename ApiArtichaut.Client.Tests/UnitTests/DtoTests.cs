using ApiArtichaut.Dtos;
using Newtonsoft.Json;

namespace ApiArtichaut.Client.Tests.UnitTests;

public class DtoTests
{
    [Fact]
    public void BookingsResponseDto_Reads_Api_Json_With_Exact_Types()
    {
        // Same format as the API: dates without time, status in capitals, prices with decimals
        const string json = """
            {"id": 6, "roomId": 1, "startDate": "2026-05-16", "endDate": "2026-05-17",
             "price": 70.10, "status": "CANCELLED"}
            """;

        var booking = JsonConvert.DeserializeObject<BookingsResponseDto>(json)!;

        Assert.Equal(new DateOnly(2026, 5, 16), booking.StartDate);
        Assert.Equal(new DateOnly(2026, 5, 17), booking.EndDate);
        Assert.Equal(70.10m, booking.Price);   // exact with decimal, not 70.09999...
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
    }

    [Fact]
    public void RoomsResponseDto_Reads_Price_As_Decimal()
    {
        var room = JsonConvert.DeserializeObject<RoomsResponseDto>("""{"id": 1, "price": 89.90}""")!;

        Assert.Equal(89.90m, room.Price);
    }
}
