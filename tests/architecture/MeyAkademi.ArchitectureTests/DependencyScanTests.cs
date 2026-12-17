using System.Reflection;
using MeyAkademi.BuildingBlocks.Contracts;
using MeyAkademi.Host;

namespace MeyAkademi.ArchitectureTests;

/// <summary>Yapıcı parametreleri, alanlar ve metot parametreleri üzerinden tip bağımlılığı denetimi.</summary>
public sealed class DependencyScanTests
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.NonPublic
        | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    [Fact] // MT-11 (b)
    [Trait("Req", "REQ-GNL-01")]
    [Trait("AC", "HK-GNL-01#1")]
    public void Module_types_use_other_contracts_only_as_the_table_allows() =>
        Assert.All(ModuleCatalog.All, module =>
        {
            var assembly = module.GetType().Assembly;
            var name = assembly.GetName().Name!["MeyAkademi.".Length..];
            var (sync, events) = ReferenceTests.Allowed[name];

            Assert.Empty(ContractViolations(name, sync, events, assembly.GetTypes(), t => t.Assembly.GetName().Name!));
        });

    [Fact] // MT-15
    [Trait("Req", "REQ-KIM-04")]
    [Trait("AC", "HK-KIM-03#3")]
    [Trait("AC", "HK-KIM-03#4")]
    public void System_queries_are_used_only_by_integration_and_jobs() =>
        Assert.All(ModuleCatalog.All, module =>
        {
            var assembly = module.GetType().Assembly;

            Assert.Empty(SystemQueryViolations(assembly.GetName().Name!, assembly.GetTypes()));
        });

    [Theory] // MT-11 (b): kuralın kendisi
    [Trait("Req", "REQ-GNL-01")]
    [Trait("AC", "HK-GNL-01#1")]
    [InlineData(typeof(Sample.Dependencies.ConstructorUser))]
    [InlineData(typeof(Sample.Dependencies.FieldUser))]
    [InlineData(typeof(Sample.Dependencies.MethodUser))]
    [InlineData(typeof(Sample.Dependencies.GenericUser))]
    [InlineData(typeof(Sample.Dependencies.LambdaUser))]
    [InlineData(typeof(Sample.Dependencies.AsyncLocalUser))]
    public void Rule_detects_a_query_interface_outside_the_synchronous_set(Type type)
    {
        // Olay izni sorgu arayüzüne yetmez; senkron küme gerekir.
        Assert.NotEmpty(ContractViolations("Sample", [], ["Other"], Family(type), t => t.Namespace!));
        Assert.Empty(ContractViolations("Sample", ["Other"], [], Family(type), t => t.Namespace!));
    }

    [Fact] // MT-11 (b): kuralın kendisi
    [Trait("Req", "REQ-GNL-01")]
    [Trait("AC", "HK-GNL-01#1")]
    public void Rule_detects_an_event_whose_publisher_is_outside_the_event_set()
    {
        var types = Family(typeof(Sample.Integration.OtherHappenedHandler));

        Assert.NotEmpty(ContractViolations("Sample", ["Other"], [], types, t => t.Namespace!));
        Assert.Empty(ContractViolations("Sample", [], ["Other"], types, t => t.Namespace!));
    }

    [Theory] // MT-15: kuralın kendisi
    [Trait("Req", "REQ-KIM-04")]
    [Trait("AC", "HK-KIM-03#3")]
    [Trait("AC", "HK-KIM-03#4")]
    [InlineData(typeof(Sample.Features.Rules.SystemQueryEndpoint), false)]
    [InlineData(typeof(Sample.Integration.SystemQueryHandler), true)]
    [InlineData(typeof(Sample.Jobs.SystemQueryJob), true)]
    public void Rule_detects_system_queries_outside_integration_and_jobs(Type type, bool allowed) =>
        Assert.Equal(allowed, SystemQueryViolations("MeyAkademi.Sample", Family(type)).Count == 0);

    private static List<string> ContractViolations(
        string module, string[] sync, string[] events, IEnumerable<Type> types, Func<Type, string> assemblyNameOf)
    {
        var violations = new List<string>();

        foreach (var (source, dependency) in Dependencies(types))
        {
            var parts = assemblyNameOf(dependency).Split('.');
            if (parts is not ["MeyAkademi", var owner, "Contracts", ..] || owner == module || owner == "BuildingBlocks")
                continue;

            var isEvent = !dependency.IsInterface && typeof(IIntegrationEvent).IsAssignableFrom(dependency);
            if ((isEvent && !events.Contains(owner)) || (dependency.IsInterface && !sync.Contains(owner)))
                violations.Add($"{source.FullName} -> {dependency.FullName}");
        }

        return violations;
    }

    private static List<string> SystemQueryViolations(string root, IEnumerable<Type> types) => Dependencies(types)
        .Where(d => d.Dependency.IsInterface
            && d.Dependency.Name.Split('`')[0].EndsWith("SystemQueries", StringComparison.Ordinal)
            && !IsUnder(d.Source.Namespace, $"{root}.Integration")
            && !IsUnder(d.Source.Namespace, $"{root}.Jobs"))
        .Select(d => $"{d.Source.FullName} -> {d.Dependency.FullName}")
        .ToList();

    private static bool IsUnder(string? space, string root) =>
        space == root || space?.StartsWith($"{root}.", StringComparison.Ordinal) == true;

    private static IEnumerable<(Type Source, Type Dependency)> Dependencies(IEnumerable<Type> types) =>
        from type in types
        from declared in type.GetConstructors(Declared).SelectMany(c => c.GetParameters()).Select(p => p.ParameterType)
            .Concat(type.GetFields(Declared).Select(f => f.FieldType))
            .Concat(type.GetMethods(Declared).SelectMany(m => m.GetParameters()).Select(p => p.ParameterType))
        from dependency in Unwrap(declared)
        select (type, dependency);

    // Dizi, ref ve generic sarmalayıcıların (IEnumerable<T>, Lazy<T>, Func<T>) içindekiler de bağımlılıktır.
    private static IEnumerable<Type> Unwrap(Type type)
    {
        if (type.HasElementType)
            return Unwrap(type.GetElementType()!);
        if (type.IsGenericType)
            return type.GetGenericArguments().SelectMany(Unwrap).Prepend(type.GetGenericTypeDefinition());
        return [type];
    }

    /// <summary>Tip ve derleyicinin ürettikleri dahil tüm iç içe tipleri.</summary>
    private static List<Type> Family(Type type) =>
        [type, .. type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic).SelectMany(Family)];
}
