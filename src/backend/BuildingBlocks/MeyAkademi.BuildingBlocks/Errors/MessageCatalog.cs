using System.Globalization;
using System.Reflection;
using System.Resources;
using MeyAkademi.BuildingBlocks.Modules;

namespace MeyAkademi.BuildingBlocks.Errors;

/// <summary>Modülün ve ortak altyapının Resources/Messages.resx metinleri.</summary>
internal sealed class MessageCatalog(ModuleRegistry modules)
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    private static readonly ResourceManager Common = For(typeof(MessageCatalog).Assembly);

    private readonly Dictionary<string, ResourceManager> _byModule = modules.Enabled
        .ToDictionary(m => m.Name, m => For(m.GetType().Assembly), StringComparer.Ordinal);

    public string? Find(string? code, int status)
    {
        if (code is not null && _byModule.TryGetValue(code.Split('.')[0], out var resources)
            && Read(resources, code) is { } text)
            return text;

        return Read(Common, string.Create(CultureInfo.InvariantCulture, $"status.{status}"));
    }

    private static ResourceManager For(Assembly assembly) =>
        new($"{assembly.GetName().Name}.Resources.Messages", assembly);

    private static string? Read(ResourceManager resources, string key)
    {
        try
        {
            return resources.GetString(key, Turkish);
        }
        catch (MissingManifestResourceException)
        {
            return null;
        }
    }
}
