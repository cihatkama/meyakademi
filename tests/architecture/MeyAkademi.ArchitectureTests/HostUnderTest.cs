using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using MeyAkademi.BuildingBlocks.Modules;
using MeyAkademi.BuildingBlocks.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MeyAkademi.ArchitectureTests;

/// <summary>Kuralların kendisini sınayan örnek modül.</summary>
internal sealed class SampleModule(
    string name,
    Action<IEndpointRouteBuilder>? map = null,
    bool canBeDisabled = true,
    string[]? dependsOn = null,
    PermissionDefinition[]? permissions = null) : IModule
{
    public string Name => name;
    public string? Schema => null;
    public bool CanBeDisabled => canBeDisabled;
    public IReadOnlyList<string> DependsOn => dependsOn ?? [];
    public IReadOnlyList<PermissionDefinition> Permissions =>
        permissions ?? [new($"{name}.items.read", [SystemRoles.Teacher])];

    public void AddServices(IServiceCollection services, IConfiguration configuration) { }

    public void MapEndpoints(IEndpointRouteBuilder group) => map?.Invoke(group);
}

/// <summary>
/// Host'u ayar geçersiz kılmayla ayağa kaldırır. <paramref name="samples"/> verilirse Host'un kataloğu
/// yerine onlar kaydedilir. Oturum "X-Session" ve "X-Permission" başlıklarından kurulur.
/// </summary>
internal sealed partial class HostUnderTest(IReadOnlyList<IModule>? samples = null, params string[] disabled)
    : WebApplicationFactory<Program>
{
    private const string MatchedHeader = "X-Matched-Route";

    public IReadOnlyList<RouteEndpoint> Endpoints =>
        Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>().ToArray();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        foreach (var module in disabled)
            builder.UseSetting($"Modules:{module}:Enabled", "false");

        builder.ConfigureServices((context, services) =>
        {
            if (samples is not null)
                services.AddModules(context.Configuration, samples);
        });
        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IStartupFilter, MatchedRouteFilter>();
            services.AddAuthentication("Test")
                .AddScheme<AuthenticationSchemeOptions, HeaderAuthentication>("Test", _ => { });
        });
    }

    /// <summary>
    /// Uç noktaya verilen oturumla istek atar. İstek hedef uç noktaya değil başka bir yere düşerse
    /// (405, 415 veya rota uyuşmazlığı) sonuç güvenilmez olduğundan <c>Matched</c> false döner.
    /// </summary>
    public async Task<(int Status, bool Matched)> SendAsync(
        RouteEndpoint endpoint, string method, string session, IEnumerable<string> permissions, CancellationToken ct)
    {
        var route = endpoint.RoutePattern.RawText!;
        var path = RouteParameter().Replace(route, m =>
        {
            var parts = m.Groups[1].Value.TrimEnd('?').Split(':');
            return parts.Skip(1).All(c => c == "guid")
                ? Guid.NewGuid().ToString()
                : throw new InvalidOperationException($"URL'de yalnız GUID kullanılır: {route}");
        });

        using var client = CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        request.Headers.Add("X-Session", session);
        foreach (var permission in permissions)
            request.Headers.Add("X-Permission", permission);

        if (method is not ("GET" or "HEAD"))
        {
            var accepts = endpoint.Metadata.GetMetadata<IAcceptsMetadata>()?.ContentTypes;
            request.Content = accepts?.Any(t => t.StartsWith("multipart/", StringComparison.Ordinal)) == true
                ? new MultipartFormDataContent { { new StringContent("x"), "x" } }
                : new StringContent("{}", Encoding.UTF8, "application/json");
        }

        using var response = await client.SendAsync(request, ct);
        var matched = response.Headers.TryGetValues(MatchedHeader, out var values) && values.Single() == route;
        return ((int)response.StatusCode, matched);
    }

    public static IEnumerable<string> Methods(Endpoint endpoint) =>
        endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods is { Count: > 0 } methods ? methods : ["GET"];

    [GeneratedRegex(@"\{([^}]+)\}")]
    private static partial Regex RouteParameter();

    private sealed class MatchedRouteFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use((context, following) =>
            {
                context.Response.OnStarting(() =>
                {
                    if (context.GetEndpoint() is RouteEndpoint matched)
                        context.Response.Headers[MatchedHeader] = matched.RoutePattern.RawText;
                    return Task.CompletedTask;
                });
                return following(context);
            });
            next(app);
        };
    }

    private sealed class HeaderAuthentication(
        IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("X-Session", out var session))
                return Task.FromResult(AuthenticateResult.NoResult());

            List<Claim> claims = [new(SessionClaims.Session, session.ToString())];
            claims.AddRange(Request.Headers["X-Permission"].Select(p => new Claim(SessionClaims.Permission, p!)));
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme.Name));
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
        }
    }
}
