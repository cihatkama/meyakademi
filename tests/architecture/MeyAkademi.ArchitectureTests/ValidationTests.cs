using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace MeyAkademi.ArchitectureTests;

public sealed class ValidationTests
{
    [Fact] // MT-18
    public async Task Validated_endpoint_types_are_visible_and_their_assembly_adds_validation()
    {
        await using var app = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(b => b.UseEnvironment("Testing"));
        var isService = app.Services.GetRequiredService<IServiceProviderIsService>();

        var handlers = app.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .Select(e => e.Metadata.GetMetadata<MethodInfo>())
            .OfType<MethodInfo>();

        Assert.All(handlers, h => Assert.Empty(Violations(
            h.GetParameters().Where(p => !isService.IsService(p.ParameterType)), h.Module.Assembly)));
    }

    [Theory] // MT-18: kuralın kendisi (bu derleme AddValidation çağırır, Host çağırmaz)
    [InlineData(nameof(VisibleHandler), true, 0)]
    [InlineData(nameof(VisibleHandler), false, 1)]
    [InlineData(nameof(HiddenHandler), true, 1)]
    [InlineData(nameof(NestedHiddenHandler), true, 1)]
    [InlineData(nameof(ScalarHandler), false, 1)]
    [InlineData(nameof(UnvalidatedHandler), false, 0)]
    public void Rule_detects_hidden_types_and_missing_registration(string handler, bool registered, int violations)
    {
        var parameters = typeof(ValidationTests).GetMethod(handler, BindingFlags.NonPublic | BindingFlags.Static)!
            .GetParameters();
        var assembly = registered ? typeof(ValidationTests).Assembly : typeof(Program).Assembly;

        Assert.Equal(violations, Violations(parameters, assembly).Count);
    }

    // Çağrılmaz; yalnız doğrulama üretecinin bu derlemede çalışmasını sağlar.
    internal static void RegisterValidation(IServiceCollection services) => services.AddValidation();

    private static void VisibleHandler(Sample.Features.Rules.ValidatedRequest request) { }
    private static void HiddenHandler(HiddenRequest request) { }
    private static void NestedHiddenHandler(Sample.Features.Rules.ListRequest request) { }
    private static void ScalarHandler([Range(1, 100)] int pageSize) { }
    private static void UnvalidatedHandler(Sample.Features.Rules.PublicRequest request) { }

    private static List<string> Violations(IEnumerable<ParameterInfo> parameters, Assembly handlerAssembly)
    {
        var seen = new HashSet<Type>();
        var violations = new List<string>();
        var validated = false;

        void Visit(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            if (type.HasElementType)
                Visit(type.GetElementType()!);
            foreach (var argument in type.GetGenericArguments())
                Visit(argument);

            var root = type.Namespace?.Split('.')[0];
            if (root is "System" or "Microsoft" || !seen.Add(type))
                return;

            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            // Konumsal record'larda öznitelik özellikte değil yapıcı parametresinde durur.
            var annotated = type.IsDefined(typeof(ValidationAttribute), true)
                || properties.Any(p => p.IsDefined(typeof(ValidationAttribute), true))
                || type.GetConstructors().SelectMany(c => c.GetParameters())
                    .Any(p => p.IsDefined(typeof(ValidationAttribute), true));
            if (annotated)
            {
                validated = true;
                if (!type.IsVisible)
                    violations.Add($"Etkin public değil: {type.FullName}");
            }

            foreach (var property in properties)
                Visit(property.PropertyType);
        }

        foreach (var parameter in parameters)
        {
            validated |= parameter.IsDefined(typeof(ValidationAttribute), true);
            Visit(parameter.ParameterType);
        }

        // AddValidation çağrısı olan derlemeye üreteç bir çözümleyici ekler.
        if (validated && !handlerAssembly.GetTypes().Any(t => t.GetInterfaces()
                .Any(i => i.FullName == "Microsoft.Extensions.Validation.IValidatableInfoResolver")))
            violations.Add($"AddValidation çağrılmıyor: {handlerAssembly.GetName().Name}");

        return violations;
    }

    internal sealed record HiddenRequest([Required] string? Code);
}
