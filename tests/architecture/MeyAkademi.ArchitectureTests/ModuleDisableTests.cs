using MeyAkademi.BuildingBlocks.Modules;
using MeyAkademi.BuildingBlocks.Security;
using MeyAkademi.Host;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MeyAkademi.ArchitectureTests;

[Trait("Req", "REQ-GNL-01")]
[Trait("AC", "HK-GNL-01#2")]
public sealed class ModuleDisableTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact] // MT-10
    public async Task Disabled_module_endpoints_return_404()
    {
        foreach (var module in ModuleCatalog.All.Where(m => m.CanBeDisabled))
        {
            // Bağımlılar da kapatılır; yoksa Host başlamaz.
            var disabled = WithDependents(ModuleCatalog.All, module.Name);

            Assert.Empty(await NotFoundViolationsAsync(samples: null, module, disabled));
        }
    }

    [Fact] // MT-10
    public void Host_does_not_start_when_a_dependency_is_disabled()
    {
        foreach (var module in ModuleCatalog.All.Where(m => m.CanBeDisabled && HasDependents(ModuleCatalog.All, m.Name)))
            AssertHostDoesNotStart(samples: null, module.Name);
    }

    [Fact] // MT-10
    public void Core_module_cannot_be_disabled()
    {
        foreach (var module in ModuleCatalog.All.Where(m => !m.CanBeDisabled))
            AssertHostDoesNotStart(samples: null, module.Name);
    }

    [Fact] // MT-10: kuralın kendisi
    public async Task Rule_passes_for_a_disabled_sample_module()
    {
        var module = Sample("alpha");

        Assert.Empty(await NotFoundViolationsAsync([module], module, ["alpha"]));
    }

    [Fact] // MT-10: kuralın kendisi; kapatılmayan modülün uçları ihlal olarak yakalanır
    public async Task Rule_detects_a_module_that_stays_reachable()
    {
        var module = Sample("alpha");

        var violations = await NotFoundViolationsAsync([module], module, disabled: []);

        Assert.Equal(2, violations.Count);
    }

    [Fact] // MT-10: kuralın kendisi
    public void Rule_detects_startup_failures_for_samples()
    {
        AssertHostDoesNotStart([Sample("alpha"), new SampleModule("beta", dependsOn: ["alpha"])], "alpha");
        AssertHostDoesNotStart([new SampleModule("core", canBeDisabled: false)], "core");
    }

    private static SampleModule Sample(string name) => new(name, group =>
    {
        group.MapGet("/items", () => Results.Ok()).RequirePermission($"{name}.items.read");
        group.MapPost("/items/{id:guid}", (Guid id) => Results.Ok()).RequirePermission($"{name}.items.read");
    });

    private static bool HasDependents(IReadOnlyList<IModule> catalog, string name) =>
        catalog.Any(m => m.DependsOn.Contains(name));

    private static string[] WithDependents(IReadOnlyList<IModule> catalog, string name) => catalog
        .Where(m => m.DependsOn.Contains(name))
        .SelectMany(m => WithDependents(catalog, m.Name))
        .Prepend(name)
        .Distinct()
        .ToArray();

    private static void AssertHostDoesNotStart(IReadOnlyList<IModule>? samples, string disabled)
    {
        using var host = new HostUnderTest(samples, disabled);

        var exception = Assert.Throws<InvalidOperationException>(() => host.Services);
        Assert.Contains($"'{disabled}'", exception.Message, StringComparison.Ordinal);
    }

    /// <summary>Modülün uçları açık Host'tan okunur, sonra <paramref name="disabled"/> kapalıyken çağrılır.</summary>
    private static async Task<List<string>> NotFoundViolationsAsync(
        IReadOnlyList<IModule>? samples, IModule module, string[] disabled)
    {
        await using var open = new HostUnderTest(samples);
        var endpoints = open.Endpoints
            .Where(e => e.Metadata.GetMetadata<ModuleMetadata>()?.Name == module.Name)
            .ToArray();
        Assert.NotEmpty(endpoints);

        await using var closed = new HostUnderTest(samples, disabled);
        var permissions = module.Permissions.Select(p => p.Code).ToArray();
        var violations = new List<string>();

        foreach (var endpoint in endpoints)
        {
            foreach (var method in HostUnderTest.Methods(endpoint))
            {
                var (status, _) = await closed.SendAsync(endpoint, method, SessionClaims.FullSession, permissions, Ct);
                if (status != StatusCodes.Status404NotFound)
                    violations.Add($"{method} {endpoint.RoutePattern.RawText}: {status}");
            }
        }

        return violations;
    }
}
