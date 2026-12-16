using MeyAkademi.Host;

namespace MeyAkademi.ArchitectureTests;

public sealed class ModuleRuleTests
{
    [Fact] // MT-04
    public void Module_exposes_only_its_module_class() =>
        Assert.All(ModuleCatalog.All, module =>
            Assert.Equal([module.GetType()], module.GetType().Assembly.GetExportedTypes()));

    [Fact] // MT-09 (kaynak girdisi ve rol denetimi ilk modülle eklenecek)
    public void Permission_codes_are_unique_and_prefixed_with_module_name()
    {
        var codes = ModuleCatalog.All.SelectMany(m => m.Permissions.Select(p => p.Code)).ToArray();

        Assert.Equal(codes.Length, codes.Distinct(StringComparer.Ordinal).Count());
        Assert.All(ModuleCatalog.All, m => Assert.All(m.Permissions,
            p => Assert.StartsWith($"{m.Name}.", p.Code, StringComparison.Ordinal)));
    }

    [Fact] // MT-11 (a)
    public void Declared_dependencies_match_the_allowed_table() =>
        Assert.All(ModuleCatalog.All, m =>
        {
            var key = ReferenceTests.Allowed.Keys.Single(k => k.Equals(m.Name, StringComparison.OrdinalIgnoreCase));
            Assert.Equal(
                ReferenceTests.Allowed[key].Sync.Order(StringComparer.OrdinalIgnoreCase),
                m.DependsOn.Order(StringComparer.OrdinalIgnoreCase),
                StringComparer.OrdinalIgnoreCase);
        });

    [Fact] // MT-11 (a): tablonun kendisi döngüsüz olmalı
    public void Synchronous_dependency_table_is_acyclic()
    {
        var done = new HashSet<string>(StringComparer.Ordinal);

        void Visit(string module, HashSet<string> path)
        {
            Assert.True(path.Add(module), $"Döngü: {module}");
            if (!done.Contains(module))
                foreach (var next in ReferenceTests.Allowed[module].Sync)
                    Visit(next, path);
            path.Remove(module);
            done.Add(module);
        }

        foreach (var module in ReferenceTests.Allowed.Keys)
            Visit(module, []);
    }
}
