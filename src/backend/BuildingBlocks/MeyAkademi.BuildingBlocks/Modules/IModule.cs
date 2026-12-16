using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MeyAkademi.BuildingBlocks.Modules;

public interface IModule
{
    /// <summary>Küçük harf; route öneki ve ayar anahtarı.</summary>
    string Name { get; }

    /// <summary>Tablosu yoksa null.</summary>
    string? Schema { get; }

    bool CanBeDisabled { get; }

    /// <summary>Senkron çağrılan modüllerin adları.</summary>
    IReadOnlyList<string> DependsOn { get; }

    IReadOnlyList<PermissionDefinition> Permissions { get; }

    void AddServices(IServiceCollection services, IConfiguration configuration);

    /// <param name="group">Yolu /api/v1/{Name} olan grup.</param>
    void MapEndpoints(IEndpointRouteBuilder group);
}

public sealed record PermissionDefinition(string Code, IReadOnlyList<string> Roles);

/// <summary>Uç noktanın hangi modüle ait olduğunu belirtir.</summary>
public sealed record ModuleMetadata(string Name);
