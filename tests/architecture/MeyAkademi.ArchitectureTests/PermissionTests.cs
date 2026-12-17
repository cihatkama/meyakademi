using System.Globalization;
using System.Reflection;
using System.Resources;
using MeyAkademi.BuildingBlocks.Modules;
using MeyAkademi.Host;

namespace MeyAkademi.ArchitectureTests;

/// <summary>MT-09'un rol ve kaynak girdisi kısmı. Benzersizlik ve önek ModuleRuleTests'tedir.</summary>
[Trait("Req", "REQ-GNL-02")]
[Trait("AC", "HK-GNL-02#1")]
public sealed class PermissionTests
{
    private static readonly string[] Roles = typeof(SystemRoles)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(f => (string)f.GetRawConstantValue()!)
        .ToArray();

    [Fact] // MT-09
    public void Permissions_have_known_roles_and_a_turkish_resource_entry() =>
        Assert.All(ModuleCatalog.All, m => Assert.Empty(Violations(m, m.GetType().Assembly)));

    [Theory] // MT-09: kuralın kendisi
    [InlineData("sample.items.read", SystemRoles.Teacher, 0)]
    [InlineData("sample.items.write", SystemRoles.Teacher, 1)] // kaynak girdisi yok
    [InlineData("sample.items.read", "Principal", 1)]
    public void Rule_detects_unknown_roles_and_missing_names(string code, string role, int violations)
    {
        var module = new SampleModule("sample", permissions: [new(code, [role])]);

        Assert.Equal(violations, Violations(module, typeof(PermissionTests).Assembly).Count);
    }

    [Fact] // MT-09: kuralın kendisi; kaynak dosyası hiç olmayan derleme
    public void Rule_detects_a_missing_resource_file() =>
        Assert.Single(Violations(new SampleModule("sample"), typeof(Program).Assembly));

    private static List<string> Violations(IModule module, Assembly assembly)
    {
        // MessageCatalog ile aynı kaynak adı.
        var resources = new ResourceManager($"{assembly.GetName().Name}.Resources.Messages", assembly);
        var violations = new List<string>();

        foreach (var permission in module.Permissions)
        {
            violations.AddRange(permission.Roles.Except(Roles).Select(r => $"Bilinmeyen rol: {r} ({permission.Code})"));
            if (string.IsNullOrWhiteSpace(Read(resources, permission.Code)))
                violations.Add($"Türkçe kaynak girdisi yok: {permission.Code}");
        }

        return violations;
    }

    private static string? Read(ResourceManager resources, string key)
    {
        try
        {
            return resources.GetString(key, CultureInfo.GetCultureInfo("tr-TR"));
        }
        catch (MissingManifestResourceException)
        {
            return null;
        }
    }
}
