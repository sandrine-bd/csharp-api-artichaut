using System.Net;
using ApiArtichaut.Client.Services;
using ApiArtichaut.Client.Tests.Fakes;

namespace ApiArtichaut.Client.Tests.UnitTests;

public class ApiClientTests
{
    // object used only by these tests to check deserialization
    private class TestDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    // Builds a real ApiClient whose HttpClient uses the fake handler instead of the network
    private static ApiClient CreateClient(FakeHttpHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("http://test/api/") });

    [Fact]
    public async Task Get_Ok_Deserializes_Json()
    {
        var client = CreateClient(new FakeHttpHandler(HttpStatusCode.OK, """{"id":1,"name":"Room 101"}"""));

        var result = await client.GetAsync<TestDto>("rooms/1");

        Assert.Equal(1, result.Value!.Id);
        Assert.Equal("Room 101", result.Value.Name);
    }

    [Fact]
    public async Task Get_Network_Failure_Returns_Network()
    {
        var client = CreateClient(new FakeHttpHandler(HttpStatusCode.OK, "", new HttpRequestException("No connection")));

        var result = await client.GetAsync<TestDto>("rooms");

        Assert.Equal(ApiError.Network, result.Error);
    }

    [Fact]
    public async Task Get_Timeout_Returns_Network()
    {
        var client = CreateClient(new FakeHttpHandler(HttpStatusCode.OK, "", new TaskCanceledException("Timeout")));

        var result = await client.GetAsync<TestDto>("rooms");

        Assert.Equal(ApiError.Network, result.Error);
    }
}