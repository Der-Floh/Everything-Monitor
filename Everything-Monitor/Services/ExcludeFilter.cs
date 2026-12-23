namespace EverythingMonitor.Services;

/// <summary>Entries of Everything's exclude list that stand for more than one folder.</summary>
internal static class ExcludeFilter
{
    private const string AnyFolder = @"*\";
    private const string RegularExpression = "regex:";
    private static readonly char[] Wildcards = ['*', '?'];

    public static string ForName(string name) => AnyFolder + name;

    public static bool IsFilter(string entry) => entry.IndexOfAny(Wildcards) >= 0 || entry.StartsWith(RegularExpression, StringComparison.OrdinalIgnoreCase);

    /// <returns>The folder name that a filter like *\node_modules stands for, or nothing for any other entry.</returns>
    public static string? NameIn(string entry) =>
        entry.StartsWith(AnyFolder, StringComparison.Ordinal) && !IsFilter(entry.Substring(AnyFolder.Length)) ? entry.Substring(AnyFolder.Length) : null;
}
