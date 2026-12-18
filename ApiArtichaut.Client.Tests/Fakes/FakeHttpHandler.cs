using System.Net;

namespace ApiArtichaut.Client.Tests.Fakes;

/// <summary>
/// Replaces the network when testing ApiClient: always returns the response chosen by the test.
/// </summary>
public class FakeHttpHandler(HttpStatusCode status, string body, Exception? exception = null) : HttpMessageHandler
{
    public HttpRequestMessage? LastRequest { get; private set; }
    public string? LastRequestBody { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        LastRequest = request;
        if (request.Content is not null)
            LastRequestBody = await request.Content.ReadAsStringAsync(token);

        if (exception is not null)
            throw exception;

        return new HttpResponseMessage(status) { Content = new StringContent(body) };
    }
}