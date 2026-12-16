using Newtonsoft.Json;

namespace ApiArtichaut.Client.Dtos;

/// <summary>
/// Credentials sent to the API to log in.
/// </summary>
public class LoginRequestDto
{
    [JsonProperty("email")]
    public required string Email { get; set; }
    
    [JsonProperty("password")]
    public required string Password { get; set; }
}