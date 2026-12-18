using Newtonsoft.Json;

namespace ApiArtichaut.Dtos;

public class BookingsResponseDto
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("guestId")]
    public int GuestId { get; set; }

    [JsonProperty("roomId")]
    public int RoomId { get; set; }

    [JsonProperty("startDate")]
    public DateOnly StartDate { get; set; }

    [JsonProperty("endDate")]
    public DateOnly EndDate { get; set; }

    [JsonProperty("roomTypeName")]
    public string? RoomTypeName { get; set; }

    [JsonProperty("roomUnitPrice")]
    public decimal RoomUnitPrice { get; set; }

    [JsonProperty("nightCount")]
    public int NightCount { get; set; }

    [JsonProperty("roomTotalPrice")]
    public decimal RoomTotalPrice { get; set; }

    [JsonProperty("services")]
    public List<Service>? Services { get; set; }

    [JsonProperty("remarks")]
    public string? Remarks { get; set; }

    [JsonProperty("guestCount")]
    public int GuestCount { get; set; }

    [JsonProperty("price")]
    public decimal Price { get; set; }

    [JsonProperty("discount")]
    public decimal Discount { get; set; }

    [JsonProperty("status")]
    public BookingStatus Status { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime? UpdatedAt { get; set; }
}

public class Service
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("unitPrice")]
    public decimal UnitPrice { get; set; }

    [JsonProperty("guestCount")]
    public int GuestCount { get; set; }

    [JsonProperty("nightCount")]
    public int NightCount { get; set; }

    [JsonProperty("total")]
    public decimal Total { get; set; }

    [JsonProperty("pricingType")]
    public string? PricingType { get; set; }
}

