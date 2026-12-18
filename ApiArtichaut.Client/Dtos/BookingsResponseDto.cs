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
    public DateTime StartDate { get; set; }

    [JsonProperty("endDate")]
    public DateTime EndDate { get; set; }

    [JsonProperty("roomTypeName")]
    public string? RoomTypeName { get; set; }

    [JsonProperty("roomUnitPrice")]
    public double RoomUnitPrice { get; set; }

    [JsonProperty("nightCount")]
    public int NightCount { get; set; }

    [JsonProperty("roomTotalPrice")]
    public double RoomTotalPrice { get; set; }

    [JsonProperty("services")]
    public List<Service>? Services { get; set; }

    [JsonProperty("remarks")]
    public string? Remarks { get; set; }

    [JsonProperty("guestCount")]
    public int GuestCount { get; set; }

    [JsonProperty("price")]
    public double Price { get; set; }

    [JsonProperty("discount")]
    public double Discount { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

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
    public double UnitPrice { get; set; }

    [JsonProperty("guestCount")]
    public int GuestCount { get; set; }

    [JsonProperty("nightCount")]
    public int NightCount { get; set; }

    [JsonProperty("total")]
    public double Total { get; set; }

    [JsonProperty("pricingType")]
    public string? PricingType { get; set; }
}

