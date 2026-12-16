using MeyAkademi.BuildingBlocks.Modules;
using Microsoft.Extensions.Configuration;

namespace MeyAkademi.BuildingBlocks.Tests;

public sealed class ModuleRegistryTests
{
    private static IConfiguration Disabled(string name) => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { [$"Modules:{name}:Enabled"] = "false" })
        .Build();

    [Fact]
    public void Disabled_module_is_left_out() =>
        Assert.Empty(ModuleRegistry.Create([new FakeModule("a")], Disabled("a")).Enabled);

    [Fact]
    public void Core_module_cannot_be_disabled() =>
        Assert.Throws<InvalidOperationException>(() =>
            ModuleRegistry.Create([new FakeModule("a", canBeDisabled: false)], Disabled("a")));

    [Fact]
    public void Enabled_module_with_disabled_dependency_stops_startup() =>
        Assert.Throws<InvalidOperationException>(() =>
            ModuleRegistry.Create([new FakeModule("a"), new FakeModule("b", dependsOn: ["a"])], Disabled("a")));

    [Fact]
    public void Duplicate_module_name_is_rejected() =>
        Assert.Throws<InvalidOperationException>(() =>
            ModuleRegistry.Create([new FakeModule("a"), new FakeModule("a")], Disabled("x")));
}
