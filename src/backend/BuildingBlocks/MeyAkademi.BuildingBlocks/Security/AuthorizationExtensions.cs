using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace MeyAkademi.BuildingBlocks.Security;

public sealed record PermissionMetadata(string Code);

public sealed record AuthenticatedSessionMetadata;

public sealed record RestrictedSessionMetadata;

public static class AuthorizationExtensions
{
    /// <summary>İşaretsiz her uç nokta tam oturum ister; anonim erişim açıkça belirtilir.</summary>
    public static IServiceCollection AddDefaultDenyAuthorization(this IServiceCollection services)
    {
        var fullSession = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .RequireClaim(SessionClaims.Session, SessionClaims.FullSession)
            .Build();

        services.AddAuthorizationBuilder()
            .SetDefaultPolicy(fullSession)
            .SetFallbackPolicy(fullSession);

        return services;
    }

    public static RouteHandlerBuilder RequirePermission(this RouteHandlerBuilder builder, string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        return builder
            .RequireAuthorization(policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(SessionClaims.Session, SessionClaims.FullSession)
                .RequireClaim(SessionClaims.Permission, code))
            .WithMetadata(new PermissionMetadata(code));
    }

    public static RouteHandlerBuilder RequireAuthenticatedSession(this RouteHandlerBuilder builder) =>
        builder.RequireAuthorization().WithMetadata(new AuthenticatedSessionMetadata());

    /// <summary>Kısıtlı oturuma da açık uçlar. Yalnız Identity kullanır.</summary>
    public static RouteHandlerBuilder RequireRestrictedSession(this RouteHandlerBuilder builder) =>
        builder.RequireAuthorization(policy => policy.RequireAuthenticatedUser())
            .WithMetadata(new RestrictedSessionMetadata());
}
