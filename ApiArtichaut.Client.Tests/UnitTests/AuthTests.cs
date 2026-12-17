using ApiArtichaut.Client.Dtos;
using ApiArtichaut.Client.Services;
using ApiArtichaut.Client.Tests.Fakes;

namespace ApiArtichaut.Client.Tests.UnitTests;

public class AuthTests
{
    [Fact]
    public async Task Login_Success_Starts_Session()
    {
        var api = new FakeApiClient(new LoginResponseDto { Token = "fake-token" });
        var session = new Session();
        var service = new AuthService(api, session);

        var result = await service.LoginAsync("guest@example.com", "password");

        Assert.Equal(ApiError.None, result.Error);
        Assert.True(session.IsActive);
    }
}