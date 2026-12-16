using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace MeyAkademi.BuildingBlocks.Security;

public interface ICurrentUser
{
    /// <summary>Oturum yoksa istisna fırlatır.</summary>
    Guid UserId { get; }

    IReadOnlyList<string> Roles { get; }

    Guid? StudentId { get; }

    bool HasPermission(string code);
}

internal sealed class HttpContextCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    public Guid UserId =>
        Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            ? id
            : throw new InvalidOperationException("Oturumda kullanıcı kimliği yok.");

    public IReadOnlyList<string> Roles =>
        User?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray() ?? [];

    public Guid? StudentId =>
        Guid.TryParse(User?.FindFirstValue(SessionClaims.StudentId), out var id) ? id : null;

    public bool HasPermission(string code) => User?.HasClaim(SessionClaims.Permission, code) ?? false;
}
