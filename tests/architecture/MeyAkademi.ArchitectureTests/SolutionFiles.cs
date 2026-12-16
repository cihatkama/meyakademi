using System.Xml.Linq;

namespace MeyAkademi.ArchitectureTests;

internal static class SolutionFiles
{
    public static string Root { get; } = FindRoot();

    public static IReadOnlyList<string> Projects { get; } = new[] { "src", "tests" }
        .SelectMany(d => Directory.EnumerateFiles(Path.Combine(Root, d), "*.csproj", SearchOption.AllDirectories))
        .ToArray();

    public static string Name(string project) => Path.GetFileNameWithoutExtension(project);

    public static IReadOnlyList<string> References(string project) => XDocument.Load(project)
        .Descendants("ProjectReference")
        .Select(r => Name(r.Attribute("Include")!.Value.Replace('\\', '/')))
        .ToArray();

    /// <summary>src/backend/Modules altındaki uygulama projeleri (Contracts ve Tests hariç).</summary>
    public static IReadOnlyList<string> ModuleProjects { get; } = Projects
        .Where(p => p.Replace('\\', '/').Contains("/src/backend/Modules/", StringComparison.Ordinal))
        .Where(p => !Name(p).EndsWith(".Contracts", StringComparison.Ordinal)
                    && !Name(p).EndsWith(".Tests", StringComparison.Ordinal))
        .ToArray();

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "MeyAkademi.slnx")))
            directory = directory.Parent;
        return directory?.FullName ?? throw new InvalidOperationException("Çözüm kökü bulunamadı.");
    }
}
