using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using MeyAkademi.BuildingBlocks.Errors;
using MeyAkademi.BuildingBlocks.Security;
using Microsoft.EntityFrameworkCore;

namespace MeyAkademi.BuildingBlocks.Tests;

public sealed class PipelineTests
{
    private const string Items = "/api/v1/sample/items";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(Items, null, null, HttpStatusCode.Unauthorized)]
    [InlineData(Items, "full", null, HttpStatusCode.Forbidden)]
    [InlineData(Items, "full", FakeModule.Permission, HttpStatusCode.OK)]
    [InlineData(Items, SessionClaims.MfaSetupRequired, FakeModule.Permission, HttpStatusCode.Forbidden)]
    [InlineData("/api/v1/sample/unmarked", null, null, HttpStatusCode.Unauthorized)]
    [InlineData("/api/v1/sample/unmarked", SessionClaims.PasswordChangeRequired, null, HttpStatusCode.Forbidden)]
    [InlineData("/api/v1/sample/unmarked", "full", null, HttpStatusCode.OK)]
    [InlineData("/api/v1/sample/restricted", SessionClaims.PasswordChangeRequired, null, HttpStatusCode.OK)]
    [InlineData("/api/v1/sample/restricted", null, null, HttpStatusCode.Unauthorized)]
    public async Task Access_is_denied_unless_granted(string path, string? session, string? permission, HttpStatusCode expected)
    {
        await using var app = new TestApp();

        var response = await app.CreateClient(session, permission).GetAsync(path, Ct);

        Assert.Equal(expected, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
    }

    [Theory]
    [InlineData(null, Items, "Oturum açmanız gerekiyor.", null)]
    [InlineData("full", Items, "Bu işlem için yetkiniz yok.", null)]
    [InlineData("full", "/api/v1/sample/missing", "Kayıt bulunamadı.", "sample.item-not-found")]
    [InlineData("full", "/api/v1/sample/nothing", "Kayıt bulunamadı.", null)]
    public async Task Errors_are_turkish_problem_details(string? session, string path, string title, string? code)
    {
        await using var app = new TestApp();

        var response = await app.CreateClient(session).GetAsync(path, Ct);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);

        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(title, problem.GetProperty("title").GetString());
        Assert.True(problem.TryGetProperty("traceId", out _));
        Assert.Equal(code, problem.TryGetProperty("code", out var value) ? value.GetString() : null);
    }

    [Fact]
    public async Task Unhandled_exception_message_is_neither_returned_nor_logged()
    {
        await using var app = new TestApp();

        var response = await app.CreateClient("full").GetAsync("/api/v1/sample/boom", Ct);
        var body = await response.Content.ReadAsStringAsync(Ct);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Contains("traceId", body, StringComparison.Ordinal);
        Assert.DoesNotContain(FakeModule.Secret, body, StringComparison.Ordinal);
        Assert.Contains(nameof(InvalidOperationException), app.Logs.Text, StringComparison.Ordinal);
        Assert.DoesNotContain(FakeModule.Secret, app.Logs.Text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(2601, 409, "sample.duplicate")]
    [InlineData(2627, 409, "sample.duplicate")]
    [InlineData(547, 400, "sample.constraint")]
    [InlineData(1205, 500, null)]
    public void Sql_errors_map_to_status_and_code(int sqlError, int status, string? code) =>
        Assert.Equal((status, code), ApiExceptionHandler.Map(new DbUpdateException(), sqlError, "sample"));

    [Fact]
    public void Concurrency_conflict_maps_to_409() =>
        Assert.Equal((409, "sample.concurrency"), ApiExceptionHandler.Map(new DbUpdateConcurrencyException(), null, "sample"));

    [Fact]
    public async Task Invalid_request_returns_field_errors()
    {
        await using var app = new TestApp();

        var response = await app.CreateClient("full", FakeModule.Permission).PostAsJsonAsync(Items, new { }, Ct);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(problem.GetProperty("errors").EnumerateObject().Any());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Server=127.0.0.1,1;Database=x;User Id=x;Password=x;TrustServerCertificate=True")]
    public async Task Readiness_fails_without_sql_server_but_liveness_succeeds(string? connectionString)
    {
        await using var app = new TestApp(connectionString);
        var client = app.CreateClient();

        var ready = await client.GetAsync("/health/ready", Ct);
        var live = await client.GetAsync("/health/live", Ct);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, ready.StatusCode);
        Assert.Equal("Unhealthy", await ready.Content.ReadAsStringAsync(Ct));
        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
    }
}
