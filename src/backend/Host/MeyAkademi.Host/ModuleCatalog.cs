using MeyAkademi.BuildingBlocks.Modules;

namespace MeyAkademi.Host;

/// <summary>Sistemdeki modüller. Yeni modül: proje referansı ve buraya bir satır.</summary>
public static class ModuleCatalog
{
    public static IReadOnlyList<IModule> All { get; } = [];
}
