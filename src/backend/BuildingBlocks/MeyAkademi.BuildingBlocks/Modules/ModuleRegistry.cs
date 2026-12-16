using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MeyAkademi.BuildingBlocks.Modules;

/// <summary>Katalogdaki modüllerden etkin olanlar.</summary>
public sealed class ModuleRegistry
{
    private ModuleRegistry(IReadOnlyList<IModule> enabled) => Enabled = enabled;

    public IReadOnlyList<IModule> Enabled { get; }

    public static ModuleRegistry Create(IReadOnlyList<IModule> catalog, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(configuration);

        var duplicate = catalog.GroupBy(m => m.Name, StringComparer.Ordinal).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
            throw new InvalidOperationException($"Modül adı yineleniyor: {duplicate.Key}");

        var enabled = catalog.Where(m => IsEnabled(m, configuration)).ToList();
        var names = enabled.Select(m => m.Name).ToHashSet(StringComparer.Ordinal);

        foreach (var module in enabled)
        {
            var missing = module.DependsOn.FirstOrDefault(d => !names.Contains(d));
            if (missing is not null)
                throw new InvalidOperationException(
                    $"'{module.Name}' modülü etkin ama bağımlı olduğu '{missing}' modülü etkin değil veya katalogda yok.");
        }

        return new ModuleRegistry(enabled);
    }

    private static bool IsEnabled(IModule module, IConfiguration configuration)
    {
        var enabled = configuration.GetValue($"Modules:{module.Name}:Enabled", defaultValue: true);
        if (!enabled && !module.CanBeDisabled)
            throw new InvalidOperationException($"'{module.Name}' çekirdek modüldür, kapatılamaz.");
        return enabled;
    }
}

public static class ModuleExtensions
{
    public static IServiceCollection AddModules(
        this IServiceCollection services, IConfiguration configuration, IReadOnlyList<IModule> catalog)
    {
        var registry = ModuleRegistry.Create(catalog, configuration);
        services.AddSingleton(registry);

        foreach (var module in registry.Enabled)
            module.AddServices(services, configuration);

        return services;
    }

    public static IEndpointRouteBuilder MapModules(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);

        foreach (var module in endpoints.ServiceProvider.GetRequiredService<ModuleRegistry>().Enabled)
        {
            var group = endpoints.MapGroup($"/api/v1/{module.Name}")
                .WithTags(module.Name)
                .WithMetadata(new ModuleMetadata(module.Name));
            module.MapEndpoints(group);
        }

        return endpoints;
    }
}
