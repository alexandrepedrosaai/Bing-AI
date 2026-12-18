using Azure.Core;
using Azure.Identity;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

// Explicit opt-in. These tests contact real Microsoft Entra ID and your deployed test API.
public class EntraLiveTests
{
    private static string? Env(string key) => Environment.GetEnvironmentVariable(key);
    [Fact]
    public async Task RealEntraTokenCanCallProtectedTestApi()
    {
        if (Env("ZENITH_RUN_ENTRA_LIVE") != "true") return;
        var tenant = Env("ZENITH_TEST_TENANT_ID") ?? throw new InvalidOperationException("Test tenant missing");
        var clientId = Env("ZENITH_TEST_CLIENT_ID") ?? throw new InvalidOperationException("Test client missing");
        var secret = Env("ZENITH_TEST_CLIENT_SECRET") ?? throw new InvalidOperationException("Use test-only secret stored securely");
        var scope = Env("ZENITH_TEST_API_SCOPE") ?? throw new InvalidOperationException("Audience /.default scope missing");
        var api = Env("ZENITH_TEST_API_URL") ?? throw new InvalidOperationException("Test endpoint missing");
        if (!Uri.TryCreate(api, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new ArgumentException("Test API must use HTTPS");
        var credential = new ClientSecretCredential(tenant, clientId, secret);
        var token = await credential.GetTokenAsync(new TokenRequestContext(new[] { scope }));
        using var http = new HttpClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(uri, "/v1/fusion/execute"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Token);
        request.Content = System.Net.Http.Json.JsonContent.Create(new { query = "Mars MOLA test", correlationId="test-entra", tenantId=tenant, purpose="research" });
        using var response = await http.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    [Fact]
    public async Task ProtectedApiRejectsMissingBearerToken()
    {
        if (Env("ZENITH_RUN_ENTRA_LIVE") != "true") return;
        var api = Env("ZENITH_TEST_API_URL") ?? throw new InvalidOperationException("Test endpoint missing");
        if (!Uri.TryCreate(api, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            throw new ArgumentException("Test API must use HTTPS");
        using var http = new HttpClient();
        using var response = await http.PostAsJsonAsync(new Uri(uri, "/v1/fusion/execute"), new { query="test", correlationId="test",tenantId="test",purpose="research" });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
