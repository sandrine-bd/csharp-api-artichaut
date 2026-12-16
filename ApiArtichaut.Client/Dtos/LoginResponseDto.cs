using Newtonsoft.Json;

namespace ApiArtichaut.Client.Dtos;

/// <summary>
/// Token and user details returned by the API after a successful login.
/// </summary>
public class LoginResponseDto
{
    [JsonProperty("token")]
    public string? Token { get; set; }
    
    [JsonProperty("role")]
    public string? Role { get; set; }
    
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }
    
    [JsonProperty("lastName")]
    public string? LastName { get; set; }
    
    /// <summary>
    /// Guest profile id, or null when the user is not a client (an admin, for example).
    /// </summary>
    [JsonProperty("guestId")]
    public int? GuestId { get; set; }
}