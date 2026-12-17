using MeyAkademi.BuildingBlocks.Security;
using MeyAkademi.Host;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace MeyAkademi.ArchitectureTests;

[Trait("Req", "REQ-KIM-08")]
[Trait("Req", "REQ-KIM-09")]
[Trait("AC", "HK-KIM-02#4")]
[Trait("AC", "HK-KIM-04#1")]
public sealed class RestrictedSessionTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact] // MT-16
    public async Task Restricted_sessions_get_403_on_every_unlisted_endpoint()
    {
        await using var host = new HostUnderTest();
        var permissions = ModuleCatalog.All.SelectMany(m => m.Permissions).Select(p => p.Code).ToArray();
        string[] exempt = [.. EndpointTests.Anonymous, .. EndpointTests.Restricted];

        Assert.Empty(await ViolationsAsync(host, exempt, permissions));
    }

    [Fact] // MT-16: kuralın kendisi
    public async Task Rule_passes_for_closed_endpoints_and_listed_exceptions()
    {
        await using var host = new HostUnderTest([new SampleModule("alpha", group =>
        {
            group.MapGet("/items", () => Results.Ok()).RequirePermission("alpha.items.read");
            group.MapPost("/items/{id:guid}", (Guid id, Sample.Features.Rules.PublicRequest body) => Results.Ok());
            group.MapDelete("/items/{id:guid}", (Guid id) => Results.Ok()).RequireAuthenticatedSession();
            group.MapGet("/password", () => Results.Ok()).RequireRestrictedSession();
        })]);

        Assert.Empty(await ViolationsAsync(host,
            [.. EndpointTests.Anonymous, "/api/v1/alpha/password"], ["alpha.items.read"]));
    }

    [Fact] // MT-16: kuralın kendisi; her iki kısıtlı oturum da ayrı ayrı yakalanır
    public async Task Rule_detects_an_endpoint_open_to_restricted_sessions()
    {
        await using var host = new HostUnderTest([new SampleModule("alpha", group =>
        {
            // İşaretsiz "yalnız oturum" politikası: kısıtlı oturum listesine girmeden kısıtlı oturuma açılır.
            group.MapPost("/items/{id:guid}", (Guid id, Sample.Features.Rules.PublicRequest body) => Results.Ok())
                .RequireAuthorization(policy => policy.RequireAuthenticatedUser());
            group.MapGet("/password", () => Results.Ok()).RequireRestrictedSession();
        })]);

        var violations = await ViolationsAsync(host, EndpointTests.Anonymous, permissions: []);

        Assert.Equal(4, violations.Count);
    }

    private static async Task<List<string>> ViolationsAsync(
        HostUnderTest host, string[] exempt, string[] permissions)
    {
        var violations = new List<string>();

        foreach (var endpoint in host.Endpoints.Where(e => !exempt.Contains(e.RoutePattern.RawText)))
        {
            foreach (var method in HostUnderTest.Methods(endpoint))
            {
                foreach (var session in new[] { SessionClaims.PasswordChangeRequired, SessionClaims.MfaSetupRequired })
                {
                    var (status, matched) = await host.SendAsync(endpoint, method, session, permissions, Ct);
                    if (status != StatusCodes.Status403Forbidden || !matched)
                        violations.Add(
                            $"{method} {endpoint.RoutePattern.RawText} [{session}]: {status}, eşleşti={matched}");
                }
            }
        }

        return violations;
    }
}
