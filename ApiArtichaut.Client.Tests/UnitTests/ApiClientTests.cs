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

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, ApiError.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized, ApiError.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden, ApiError.Forbidden)]
    [InlineData(HttpStatusCode.NotFound, ApiError.NotFound)]
    [InlineData(HttpStatusCode.Conflict, ApiError.Conflict)]
    [InlineData(HttpStatusCode.InternalServerError, ApiError.ServerError)]
    [InlineData(HttpStatusCode.ServiceUnavailable, ApiError.ServerError)]
    [InlineData(HttpStatusCode.TooManyRequests, ApiError.Unknown)]
    public async Task Get_Http_Error_Returns_Matching_ApiError(HttpStatusCode status, ApiError expected)
    {
        var client = CreateClient(new FakeHttpHandler(status, "error from the API"));

        var result = await client.GetAsync<TestDto>("rooms");

        Assert.Equal(expected, result.Error);
        Assert.Null(result.Value);
        // The body of the error response is kept as the message
        Assert.Equal("error from the API", result.Message);
    }

    [Fact]
    public async Task Get_Empty_Body_Returns_EmptyResponse()
    {
        var client = CreateClient(new FakeHttpHandler(HttpStatusCode.OK, ""));

        var result = await client.GetAsync<TestDto>("rooms");

        Assert.Equal(ApiError.EmptyResponse, result.Error);
    }

    [Fact]
    public async Task Get_Invalid_Json_Returns_InvalidResponse()
    {
        var client = CreateClient(new FakeHttpHandler(HttpStatusCode.OK, "not json"));

        var result = await client.GetAsync<TestDto>("rooms");

        Assert.Equal(ApiError.InvalidResponse, result.Error);
    }

    [Fact]
    public async Task Get_Json_Null_Returns_InvalidResponse()
    {
        var client = CreateClient(new FakeHttpHandler(HttpStatusCode.OK, "null"));

        var result = await client.GetAsync<TestDto>("rooms");

        Assert.Equal(ApiError.InvalidResponse, result.Error);
    }

    [Fact]
    public async Task Get_Calls_The_Url_Under_The_Base_Address()
    {
        var handler = new FakeHttpHandler(HttpStatusCode.OK, """{"id":1,"name":"Room 101"}""");
        var client = CreateClient(handler);

        await client.GetAsync<TestDto>("rooms/1");

        Assert.Equal(HttpMethod.Get, handler.LastRequest!.Method);
        Assert.Equal("http://test/api/rooms/1", handler.LastRequest.RequestUri!.ToString());
    }

    [Fact]
    public async Task Post_Sends_Body_As_Json()
    {
        var handler = new FakeHttpHandler(HttpStatusCode.OK, """{"id":2,"name":"Created"}""");
        var client = CreateClient(handler);

        await client.PostAsync<TestDto>("bookings", new { guestCount = 2 });

        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("application/json", handler.LastRequest.Content!.Headers.ContentType!.MediaType);
        Assert.Equal("""{"guestCount":2}""", handler.LastRequestBody);
    }

    [Fact]
    public async Task Post_Ok_Deserializes_Json()
    {
        var client = CreateClient(new FakeHttpHandler(HttpStatusCode.OK, """{"id":2,"name":"Created"}"""));

        var result = await client.PostAsync<TestDto>("bookings", new { guestCount = 2 });

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value!.Id);
    }

    [Fact]
    public async Task Post_Conflict_Returns_Conflict()
    {
        var client = CreateClient(new FakeHttpHandler(HttpStatusCode.Conflict, "Room not available"));

        var result = await client.PostAsync<TestDto>("bookings", new { guestCount = 2 });

        Assert.Equal(ApiError.Conflict, result.Error);
        Assert.Equal("Room not available", result.Message);
    }

    [Fact]
    public async Task Post_Network_Failure_Returns_Network()
    {
        var client = CreateClient(new FakeHttpHandler(HttpStatusCode.OK, "", new HttpRequestException("No connection")));

        var result = await client.PostAsync<TestDto>("bookings", new { guestCount = 2 });

        Assert.Equal(ApiError.Network, result.Error);
    }

    [Fact]
    public async Task SetBearerToken_Sends_Authorization_Header()
    {
        var handler = new FakeHttpHandler(HttpStatusCode.OK, """{"id":1,"name":"Room 101"}""");
        var client = CreateClient(handler);

        client.SetBearerToken("my-token");
        await client.GetAsync<TestDto>("rooms");

        var authorization = handler.LastRequest!.Headers.Authorization;
        Assert.Equal("Bearer", authorization!.Scheme);
        Assert.Equal("my-token", authorization.Parameter);
    }

    [Fact]
    public async Task Without_Token_No_Authorization_Header_Is_Sent()
    {
        var handler = new FakeHttpHandler(HttpStatusCode.OK, """{"id":1,"name":"Room 101"}""");
        var client = CreateClient(handler);

        await client.GetAsync<TestDto>("room-types");

        Assert.Null(handler.LastRequest!.Headers.Authorization);
    }
}
