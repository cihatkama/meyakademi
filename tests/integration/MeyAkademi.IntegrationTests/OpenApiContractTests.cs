using System.Net;
using System.Text.Json.Nodes;
using MeyAkademi.BuildingBlocks.Modules;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MeyAkademi.IntegrationTests;

/// <summary>
/// Sözleşme (S) testi. API değiştiğinde test düşer ve üretilen belgeyi test çıktı klasörüne
/// "openapi.v1.received.json" adıyla yazar. Fark <c>docs/20-mimari/api</c> sözleşmesiyle uyumluysa
/// dosya, incelemeden geçecek bir değişiklik olarak <c>openapi.v1.json</c> üzerine kopyalanır.
/// </summary>
public sealed class OpenApiContractTests
{
    private const string Document = "/openapi/v1.json";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string Approved => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "openapi.v1.json"));

    [Fact]
    [Trait("Req", "REQ-GNL-01")]
    [Trait("AC", "HK-GNL-01#1")]
    public async Task Generated_document_matches_the_approved_copy()
    {
        await using var app = Host("Testing");

        var generated = await app.CreateClient().GetStringAsync(Document, Ct);

        if (!Matches(Approved, generated))
        {
            var received = Path.Combine(AppContext.BaseDirectory, "openapi.v1.received.json");
            await File.WriteAllTextAsync(received, generated, Ct);
            Assert.Fail($"OpenAPI belgesi onaylı kopyadan farklı. Üretilen belge: {received}");
        }
    }

    [Fact] // Karşılaştırmanın kendisi: onaysız bir uç nokta yakalanır.
    [Trait("Req", "REQ-GNL-01")]
    [Trait("AC", "HK-GNL-01#1")]
    public async Task Comparison_detects_an_unapproved_endpoint()
    {
        await using var app = Host("Testing").WithWebHostBuilder(builder => builder.ConfigureTestServices(
            services => services.AddModules(new ConfigurationBuilder().Build(), [new UnapprovedModule()])));

        var generated = await app.CreateClient().GetStringAsync(Document, Ct);

        Assert.Contains("/api/v1/unapproved/items", generated, StringComparison.Ordinal);
        Assert.False(Matches(Approved, generated));
    }

    [Theory]
    [Trait("Req", "REQ-KIM-03")]
    [Trait("AC", "HK-KIM-03#1")]
    [InlineData("Production")]
    [InlineData("Staging")]
    public async Task Document_is_not_published_outside_development_and_testing(string environment)
    {
        await using var app = Host(environment);

        var response = await app.CreateClient().GetAsync(Document, Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static WebApplicationFactory<Program> Host(string environment) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseEnvironment(environment));

    private static bool Matches(string approved, string generated) =>
        JsonNode.DeepEquals(JsonNode.Parse(approved), JsonNode.Parse(generated));

    private sealed class UnapprovedModule : IModule
    {
        public string Name => "unapproved";
        public string? Schema => null;
        public bool CanBeDisabled => true;
        public IReadOnlyList<string> DependsOn => [];
        public IReadOnlyList<PermissionDefinition> Permissions => [];
        public void AddServices(IServiceCollection services, IConfiguration configuration) { }
        public void MapEndpoints(IEndpointRouteBuilder group) => group.MapGet("/items", () => Results.Ok());
    }
}
