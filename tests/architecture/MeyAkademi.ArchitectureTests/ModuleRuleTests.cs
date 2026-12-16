using MeyAkademi.Host;

namespace MeyAkademi.ArchitectureTests;

public sealed class ModuleRuleTests
{
    [Fact] // MT-04
    public void Module_exposes_only_its_module_class_and_feature_data_types() =>
        Assert.All(ModuleCatalog.All, module =>
        {
            var assembly = module.GetType().Assembly;
            Assert.Equal([module.GetType()], assembly.GetExportedTypes()
                .Where(t => !IsFeatureDataType(t, assembly.GetName().Name!)));
        });

    [Theory] // MT-04: kuralın kendisi
    [InlineData(typeof(Sample.Features.Rules.PublicRequest), true)]
    [InlineData(typeof(Sample.Features.Rules.PublicKind), true)]
    [InlineData(typeof(Sample.Features.Rules.UnsealedRecord), false)]
    [InlineData(typeof(Sample.Features.Rules.SealedClass), false)]
    [InlineData(typeof(Sample.Features.Rules.PublicContainer.NestedRequest), false)]
    [InlineData(typeof(Sample.Data.RecordOutsideFeatures), false)]
    public void Only_top_level_sealed_records_and_enums_under_features_may_be_public(Type type, bool allowed) =>
        Assert.Equal(allowed, IsFeatureDataType(type, "MeyAkademi.Sample"));

    private static bool IsFeatureDataType(Type type, string assemblyName) =>
        !type.IsNested
        && type.Namespace?.StartsWith($"{assemblyName}.Features.", StringComparison.Ordinal) == true
        && (type.IsEnum || (type.IsClass && type.IsSealed && type.GetMethod("<Clone>$") is not null));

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
