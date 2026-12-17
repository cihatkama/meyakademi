using System.Net;

namespace MeyAkademi.BuildingBlocks.Tests;

/// <summary>SPA kabuğu anonim okunur; bunun dışında varsayılan ret sürer.</summary>
public sealed class SpaTests : IDisposable
{
    private const string Shell = "<!doctype html><title>kabuk</title>";

    private readonly string _webRoot = Directory.CreateTempSubdirectory("mey-spa-").FullName;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose() => Directory.Delete(_webRoot, recursive: true);

    private TestApp AppWithShell()
    {
        File.WriteAllText(Path.Combine(_webRoot, "index.html"), Shell);
        Directory.CreateDirectory(Path.Combine(_webRoot, "assets"));
        File.WriteAllText(Path.Combine(_webRoot, "assets", "app.js"), "export {};");
        return new TestApp(webRoot: _webRoot);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/index.html")]
    [InlineData("/denemeler")]
    [InlineData("/a/b")]
    [InlineData("/apiler")]
    public async Task Shell_is_served_anonymously_with_security_headers(string path)
    {
        await using var app = AppWithShell();

        var response = await app.CreateClient().GetAsync(path, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(Shell, await response.Content.ReadAsStringAsync(Ct));
        Assert.True(response.Headers.CacheControl?.NoCache);
        Assert.Contains("script-src 'self'", response.Headers.GetValues("Content-Security-Policy").Single(), StringComparison.Ordinal);
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
    }

    [Fact]
    public async Task Assets_are_served_anonymously()
    {
        await using var app = AppWithShell();

        var response = await app.CreateClient().GetAsync("/assets/app.js", Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/javascript", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("GET", "/api")]
    [InlineData("GET", "/api/v1/sample/items")]
    [InlineData("GET", "/api/v1/sample/unmarked")]
    [InlineData("GET", "/api/v1/sample/nothing")]
    [InlineData("GET", "/API/nothing")]
    [InlineData("GET", "/health")]
    [InlineData("GET", "/openapi/nothing")]
    [InlineData("GET", "/assets/missing.js")]
    [InlineData("GET", "/appsettings.json")]
    [InlineData("POST", "/")]
    [InlineData("POST", "/denemeler")]
    public async Task Everything_else_stays_denied_for_anonymous(string method, string path)
    {
        await using var app = AppWithShell();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);

        var response = await app.CreateClient().SendAsync(request, Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Health_is_not_replaced_by_the_shell()
    {
        await using var app = AppWithShell();

        var response = await app.CreateClient().GetAsync("/health/ready", Ct);

        Assert.Equal("Unhealthy", await response.Content.ReadAsStringAsync(Ct));
    }

    [Fact]
    public async Task Without_a_built_shell_nothing_is_opened()
    {
        await using var app = new TestApp(webRoot: _webRoot);

        var response = await app.CreateClient().GetAsync("/", Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
