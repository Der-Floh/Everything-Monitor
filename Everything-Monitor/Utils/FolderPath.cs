namespace EverythingMonitor.Utils;

/// <summary>Handles paths the way Everything writes them: a drive is "C:" without a backslash.</summary>
internal static class FolderPath
{
    private const char Separator = '\\';

    public static bool IsDrive(string path) => path.EndsWith(":", StringComparison.Ordinal);

    public static string? ParentOf(string path) => path.LastIndexOf(Separator) is var end and > 0 ? path.Substring(0, end) : null;

    public static string NameOf(string path) => path.Substring(path.LastIndexOf(Separator) + 1);

    /// <summary>The folder itself, then the one it's in, and so on up to the drive.</summary>
    public static IEnumerable<string> SelfAndParentsOf(string path)
    {
        for (var current = path; current is not null; current = ParentOf(current))
            yield return current;
    }

    public static string Combine(string parent, string name) => parent + Separator + name;

    /// <summary>The form Windows needs, because "C:" alone means the current folder on that drive.</summary>
    public static string ToWindowsPath(string path) => IsDrive(path) ? path + Separator : path;
}
