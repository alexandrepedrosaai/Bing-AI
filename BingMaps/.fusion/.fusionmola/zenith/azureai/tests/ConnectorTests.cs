using System.Net;
using System.Text;
using Zenith.Connectors;
using Xunit;

public class ConnectorTests
{
    private sealed class StaticToken : IAccessTokenProvider
    {
        public Task<string> GetTokenAsync(string scope, CancellationToken cancellationToken = default)
            => Task.FromResult("unit-test-token");
    }
    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(respond(request));
    }
    private static HttpResponseMessage Ok(string json) => new(HttpStatusCode.OK)
    { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    [Fact] public async Task SearchUsesBearerAndExpectedEndpoint()
    {
        using var http = new HttpClient(new Handler(req => {
            Assert.Equal(HttpMethod.Post, req.Method);
            Assert.Equal("Bearer", req.Headers.Authorization?.Scheme);
            Assert.Equal("unit-test-token", req.Headers.Authorization?.Parameter);
            Assert.Contains("/indexes/mars/docs/search.post.search", req.RequestUri!.PathAndQuery);
            return Ok("{\"value\":[]}");
        }));
        var connector = new AzureSearchConnector(http, new StaticToken(), new Uri("https://example.search.windows.net"), "mars");
        using var doc = await connector.SearchAsync("MOLA polar");
        Assert.Equal(0, doc.RootElement.GetProperty("value").GetArrayLength());
    }
    [Fact] public async Task FoundryUsesBearer()
    {
        using var http = new HttpClient(new Handler(req => {
            Assert.Equal("Bearer", req.Headers.Authorization?.Scheme);
            Assert.Equal("/openai/v1/responses",req.RequestUri!.AbsolutePath);
            return Ok("{\"output\":[]}");
        }));
        var connector = new FoundryResponsesConnector(http, new StaticToken(), new Uri("https://example.openai.azure.com"), "approved-model");
        using var doc = await connector.GenerateAsync("Describe this elevation map");
        Assert.True(doc.RootElement.TryGetProperty("output", out _));
    }
    [Fact] public void SearchRejectsInsecureEndpoint() => Assert.Throws<ArgumentException>(() =>
        AzureSearchConnector.BuildUrl(new Uri("http://example.search.windows.net"), "mars"));
    [Fact] public void SearchRejectsInvalidIndex() => Assert.Throws<ArgumentException>(() =>
        AzureSearchConnector.BuildUrl(new Uri("https://example.search.windows.net"), "../other"));
    [Fact] public void FoundryRejectsUnapprovedHost() => Assert.Throws<ArgumentException>(() =>
        FoundryResponsesConnector.BuildUrl(new Uri("https://random.invalid")));
    [Fact] public async Task SearchSurfacesUnauthorized()
    {
        using var http = new HttpClient(new Handler(_ => new HttpResponseMessage(HttpStatusCode.Forbidden)));
        var connector = new AzureSearchConnector(http, new StaticToken(), new Uri("https://example.search.windows.net"), "mars");
        await Assert.ThrowsAsync<HttpRequestException>(() => connector.SearchAsync("Mars"));
    }
}
