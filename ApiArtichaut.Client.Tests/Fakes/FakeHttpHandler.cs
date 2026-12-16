using System.Net;

namespace ApiArtichaut.Client.Tests.Fakes;

/// <summary>
/// Replaces the network when testing ApiClient: always returns the response chosen by the test.
/// </summary>
public class FakeHttpHandler(HttpStatusCode status, string body) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        => Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });
}
