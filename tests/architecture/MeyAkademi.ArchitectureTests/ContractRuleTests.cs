using System.Reflection;
using System.Text.RegularExpressions;
using MeyAkademi.BuildingBlocks.Contracts;
using static MeyAkademi.ArchitectureTests.SolutionFiles;

namespace MeyAkademi.ArchitectureTests;

[Trait("Req", "REQ-GNL-01")]
[Trait("AC", "HK-GNL-01#1")]
public sealed class ContractRuleTests
{
    [Fact] // MT-05
    public void Module_contracts_contain_only_allowed_types_and_well_named_events()
    {
        var types = Projects
            .Where(p => p.Replace('\\', '/').Contains("/src/backend/Modules/", StringComparison.Ordinal))
            .Select(Name)
            .Where(n => n.EndsWith(".Contracts", StringComparison.Ordinal))
            .SelectMany(n => Assembly.Load(n).GetExportedTypes()
                .Select(t => (Module: n.Split('.')[1].ToLowerInvariant(), Type: t)))
            .ToArray();

        Assert.Empty(Violations(types));
    }

    [Theory] // MT-05: kuralın kendisi
    [InlineData(typeof(Sample.Contracts.IQueries), true)]
    [InlineData(typeof(Sample.Contracts.Summary), true)]
    [InlineData(typeof(Sample.Contracts.Kind), true)]
    [InlineData(typeof(Sample.Contracts.Permissions), true)]
    [InlineData(typeof(Sample.Contracts.Happened), true)]
    [InlineData(typeof(Sample.Contracts.OpenRecord), false)]
    [InlineData(typeof(Sample.Contracts.Service), false)]
    [InlineData(typeof(Sample.Contracts.Helper), false)]
    [InlineData(typeof(Sample.Contracts.ValueRecord), false)]
    [InlineData(typeof(Sample.Contracts.Unnamed), false)]
    [InlineData(typeof(Sample.Contracts.NotAnEvent), false)]
    [InlineData(typeof(Sample.Contracts.WrongModule), false)]
    [InlineData(typeof(Sample.Contracts.Unversioned), false)]
    public void Rule_detects_disallowed_contract_types(Type type, bool allowed) =>
        Assert.Equal(allowed, Violations([("sample", type)]).Count == 0);

    [Fact] // MT-05: kuralın kendisi
    public void Rule_detects_a_duplicate_event_name() =>
        Assert.Single(Violations(
            [("sample", typeof(Sample.Contracts.Happened)), ("sample", typeof(Sample.Contracts.HappenedCopy))]));

    private static List<string> Violations(IReadOnlyList<(string Module, Type Type)> types)
    {
        var violations = new List<string>();

        foreach (var (module, type) in types)
        {
            var isRecord = type.IsClass && type.IsSealed && type.GetMethod("<Clone>$") is not null;
            if (!(type.IsInterface || type.IsEnum || isRecord || IsConstantClass(type)))
                violations.Add($"İzin verilmeyen tip: {type.FullName}");

            var name = type.GetCustomAttribute<IntegrationEventAttribute>()?.Name;
            var isEvent = !type.IsInterface && typeof(IIntegrationEvent).IsAssignableFrom(type);
            if (isEvent != (name is not null)
                || (name is not null && !Regex.IsMatch(name, $@"^{Regex.Escape(module)}\..+\.v[1-9][0-9]*$")))
                violations.Add($"Olay arayüzü veya adı hatalı: {type.FullName}");
        }

        violations.AddRange(types
            .Select(t => t.Type.GetCustomAttribute<IntegrationEventAttribute>()?.Name)
            .OfType<string>()
            .GroupBy(n => n, StringComparer.Ordinal)
            .Where(g => g.Count() > 1)
            .Select(g => $"Olay adı yineleniyor: {g.Key}"));

        return violations;
    }

    private static bool IsConstantClass(Type type) =>
        type.IsClass && type.IsAbstract && type.IsSealed
        && type.GetMembers(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .All(m => m is FieldInfo { IsLiteral: true });
}
