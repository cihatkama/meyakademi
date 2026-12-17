using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MeyAkademi.BuildingBlocks.Errors;
using MeyAkademi.BuildingBlocks.Modules;
using MeyAkademi.BuildingBlocks.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MeyAkademi.BuildingBlocks.Tests;

// Yerleşik doğrulama üreteci yalnız erişilebilirliği public olan tipleri keşfeder; internal tip sessizce doğrulanmaz.
public sealed record SampleRequest([Required] string? Code);

internal sealed class FakeModule(
    string name = "sample", bool canBeDisabled = true, IReadOnlyList<string>? dependsOn = null) : IModule
{
    public const string Permission = "sample.items.read";
    public const string Secret = "gizli-deger-12345";

    public string Name => name;
    public string? Schema => null;
    public bool CanBeDisabled => canBeDisabled;
    public IReadOnlyList<string> DependsOn => dependsOn ?? [];
    public IReadOnlyList<PermissionDefinition> Permissions => [new(Permission, [SystemRoles.Teacher])];

    public void AddServices(IServiceCollection services, IConfiguration configuration) => services.AddValidation();

    public void MapEndpoints(IEndpointRouteBuilder group)
    {
        group.MapGet("/items", () => Results.Ok()).RequirePermission(Permission);
        group.MapGet("/unmarked", () => Results.Ok());
        group.MapGet("/restricted", () => Results.Ok()).RequireRestrictedSession();
        group.MapGet("/missing", () => Problems.NotFound("sample.item-not-found")).RequireAuthenticatedSession();
        group.MapGet("/boom", IResult () => throw new InvalidOperationException(Secret)).RequireAuthenticatedSession();
        group.MapPost("/items", (SampleRequest request) => Results.Ok()).RequirePermission(Permission);
    }
}

/// <summary>Kimliği "X-Session" ve "X-Permission" başlıklarından kurar.</summary>
internal sealed class HeaderAuthentication(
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

internal sealed class CollectingLoggerProvider : ILoggerProvider, ILogger
{
    private readonly ConcurrentQueue<string> _entries = new();

    public string Text => string.Join('\n', _entries);

    public ILogger CreateLogger(string categoryName) => this;
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
        Func<TState, Exception?, string> formatter) => _entries.Enqueue(formatter(state, exception) + exception);

    public void Dispose() { }
}

internal sealed class TestApp(string? connectionString = null, string? webRoot = null) : WebApplicationFactory<Program>
{
    public CollectingLoggerProvider Logs { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        if (webRoot is not null)
            builder.UseWebRoot(webRoot);
        if (connectionString is not null)
            builder.UseSetting("ConnectionStrings:sample", connectionString);

        builder.ConfigureLogging(logging => logging.AddProvider(Logs));
        builder.ConfigureTestServices(services =>
        {
            // Üretim yolu: kayıt ve FakeModule.AddServices çağrısı Host ile aynı yöntemden geçer.
            services.AddModules(new ConfigurationBuilder().Build(), [new FakeModule()]);
            services.AddAuthentication("Test")
                .AddScheme<AuthenticationSchemeOptions, HeaderAuthentication>("Test", _ => { });
        });
    }

    public HttpClient CreateClient(string? session, string? permission = null)
    {
        var client = CreateClient();
        if (session is not null)
            client.DefaultRequestHeaders.Add("X-Session", session);
        if (permission is not null)
            client.DefaultRequestHeaders.Add("X-Permission", permission);
        return client;
    }
}
