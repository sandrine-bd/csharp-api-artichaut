using Newtonsoft.Json;
using ApiArtichaut.Dtos;

namespace ApiArtichaut.Dtos;

public class RoomsResponse
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("number")]
    public int Number { get; set; }

    [JsonProperty("typeId")]
    public int TypeId { get; set; }

    [JsonProperty("price")]
    public double Price { get; set; }

    [JsonProperty("capacity")]
    public int Capacity { get; set; }

    [JsonProperty("discount")]
    public double Discount { get; set; }

    [JsonProperty("available")]
    public bool Available { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime? UpdatedAt { get; set; }
}