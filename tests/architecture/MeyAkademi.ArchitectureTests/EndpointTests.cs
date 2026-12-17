using MeyAkademi.BuildingBlocks.Modules;
using MeyAkademi.BuildingBlocks.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace MeyAkademi.ArchitectureTests;

public sealed class EndpointTests
{
    // Sabit istisna listeleri (MT-08). Ekleme, inceleme gerektirir.
    internal static readonly string[] Anonymous = ["/health/live", "/health/ready", "/openapi/{documentName}.json"];
    private static readonly string[] AuthenticatedOnly = [];
    internal static readonly string[] Restricted = [];

    private static async Task<IReadOnlyList<RouteEndpoint>> EndpointsAsync()
    {
        await using var app = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b => b.UseEnvironment("Testing"));
        return app.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>().ToArray();
    }

    [Fact] // MT-08
    public async Task Every_endpoint_requires_a_registered_permission_or_is_a_listed_exception()
    {
        var endpoints = await EndpointsAsync();
        var permissions = Host.ModuleCatalog.All.SelectMany(m => m.Permissions).Select(p => p.Code)
            .ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(endpoints);

        Assert.All(endpoints, e =>
        {
            var route = e.RoutePattern.RawText!;
            if (e.Metadata.GetMetadata<IAllowAnonymous>() is not null)
                Assert.Contains(route, Anonymous);
            else if (e.Metadata.GetMetadata<RestrictedSessionMetadata>() is not null)
                Assert.Contains(route, Restricted);
            else if (e.Metadata.GetMetadata<AuthenticatedSessionMetadata>() is not null)
                Assert.Contains(route, AuthenticatedOnly);
            else
                Assert.Contains(e.Metadata.GetMetadata<PermissionMetadata>()?.Code ?? $"izinsiz: {route}", permissions);
        });
    }

    [Fact] // MT-07
    public async Task Module_endpoints_are_under_their_versioned_prefix()
    {
        var endpoints = await EndpointsAsync();

        Assert.All(endpoints, e =>
        {
            var route = e.RoutePattern.RawText!;
            var module = e.Metadata.GetMetadata<ModuleMetadata>();
            if (module is not null)
                Assert.StartsWith($"/api/v1/{module.Name}/", route, StringComparison.Ordinal);
            else
                Assert.False(route.StartsWith("/api", StringComparison.OrdinalIgnoreCase), route);
        });
    }
}
