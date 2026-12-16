using static MeyAkademi.ArchitectureTests.SolutionFiles;

namespace MeyAkademi.ArchitectureTests;

public sealed class ReferenceTests
{
    private const string Prefix = "MeyAkademi.";

    // mimari.md Bölüm 3.1 tablosu: (senkron, olay). Tablo değişirse birlikte güncellenir.
    internal static readonly IReadOnlyDictionary<string, (string[] Sync, string[] Events)> Allowed =
        new Dictionary<string, (string[], string[])>(StringComparer.Ordinal)
        {
            ["Identity"] = ([], ["Students"]),
            ["Academics"] = (["Identity"], []),
            ["Students"] = (["Academics", "Identity"], []),
            ["Assessment"] = (["Academics", "Students"], ["Students"]),
            ["Analytics"] = (["Assessment", "Students", "Academics"], ["Assessment", "Students"]),
            ["Reporting"] = (["Analytics", "Assessment", "Students", "Academics"], []),
            ["Audit"] = (["Identity", "Students"], ["Students"]),
        };

    [Fact] // MT-01
    public void Module_references_only_allowed_projects()
    {
        foreach (var project in ModuleProjects)
        {
            var module = Name(project)[Prefix.Length..];
            Assert.True(Allowed.TryGetValue(module, out var rule), $"{module}, mimari.md 3.1 tablosunda yok.");
            string[] allowed =
            [
                $"{Prefix}BuildingBlocks", $"{Prefix}{module}.Contracts",
                .. rule.Sync.Union(rule.Events).Select(m => $"{Prefix}{m}.Contracts"),
            ];
            Assert.Empty(References(project).Except(allowed));
        }
    }

    [Fact] // MT-02
    public void Contracts_depend_only_on_building_block_contracts()
    {
        var contracts = Projects.Where(p => Name(p).EndsWith(".Contracts", StringComparison.Ordinal)).ToArray();
        Assert.NotEmpty(contracts);

        foreach (var project in contracts)
        {
            Assert.Empty(References(project).Except([$"{Prefix}BuildingBlocks.Contracts"]));
            var text = File.ReadAllText(project);
            Assert.DoesNotContain("PackageReference", text, StringComparison.Ordinal);
            Assert.DoesNotContain("FrameworkReference", text, StringComparison.Ordinal);
        }
    }

    [Fact] // MT-02: derlenmiş çıktı
    public void Building_block_contracts_assembly_uses_only_the_base_library()
    {
        var references = typeof(BuildingBlocks.Contracts.IIntegrationEvent).Assembly.GetReferencedAssemblies();

        Assert.All(references, r => Assert.True(
            r.Name!.StartsWith("System", StringComparison.Ordinal)
            && !r.Name.StartsWith("System.Data", StringComparison.Ordinal), r.Name));
    }

    [Fact] // MT-03
    public void Only_host_and_own_tests_reference_module_implementations()
    {
        var modules = ModuleProjects.Select(Name).ToHashSet(StringComparer.Ordinal);

        foreach (var project in Projects)
        {
            var name = Name(project);
            var forbidden = References(project)
                .Where(r => modules.Contains(r) && name != $"{Prefix}Host" && name != $"{r}.Tests")
                .ToArray();
            Assert.Empty(forbidden);
        }
    }

    [Fact] // MT-03: ortak altyapı modüle bağlanmaz
    public void Building_blocks_reference_no_module()
    {
        string[] shared = [$"{Prefix}BuildingBlocks", $"{Prefix}BuildingBlocks.Contracts"];
        var projects = Projects.Where(p => shared.Contains(Name(p))).ToArray();

        Assert.Equal(2, projects.Length);
        Assert.All(projects, p => Assert.Empty(References(p).Except(shared)));
    }

    [Fact]
    public void Every_module_project_is_in_the_host_catalog()
    {
        var catalog = Host.ModuleCatalog.All.Select(m => m.GetType().Assembly.GetName().Name!);

        Assert.Equal(ModuleProjects.Select(Name).Order(StringComparer.Ordinal), catalog.Order(StringComparer.Ordinal));
    }
}
