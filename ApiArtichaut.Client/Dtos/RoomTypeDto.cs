using Newtonsoft.Json;

namespace ApiArtichaut.Client.Dtos;

/// <summary>
///  Room type returned by the API (standard, luxe, suite).
/// </summary>
public class RoomTypeDto
{
    [JsonProperty("id")]
    public int Id { get; set; }
    
    [JsonProperty("title")]
    public string? Title { get; set; }
}