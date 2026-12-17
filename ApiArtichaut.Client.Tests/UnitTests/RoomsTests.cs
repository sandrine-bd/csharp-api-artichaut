using ApiArtichaut.Dtos;
using Newtonsoft.Json;

namespace ApiArtichaut.Client.Tests.UnitTests;

public class RoomsTests
{
    private RoomsResponse Read(string json)
    {
        return JsonConvert.DeserializeObject<RoomsResponse>(json)!;
    }
    
    [Fact]
    public void Json_Deserialize ()
    {
        
    }
}