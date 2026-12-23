using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Services;

/// <summary>Tells what kind of folder an entry of the exclude list stands for.</summary>
internal static class ExcludedKinds
{
    /// <returns>Nothing if neither its place nor its name says enough.</returns>
    public static FolderKind? Find(string entry) =>
        FindRule(entry) ?? SuggestionCatalog.KindsByWord.FirstOrDefault(kind => kind.Word.IsMatch(FolderPath.NameOf(entry))).Kind;

    /// <summary>Finds the rules for folders like "bin", whose names alone say too little.</summary>
    public static IReadOnlyDictionary<string, SuggestionRule> FindByNeighbor(EverythingSession session, IReadOnlyList<string> entries)
    {
        var found = new Dictionary<string, SuggestionRule>();
        foreach (var rule in SuggestionCatalog.Rules)
        {
            var folders = entries.Where(entry => rule.NameOf(entry) is not null).ToList();
            if (rule.Neighbor is not { } neighbor || folders.Count == 0)
                continue;

            var parents = SuggestionFinder.FindParentsOf(session, neighbor);
            foreach (var folder in folders.Where(folder => FolderPath.ParentOf(folder) is { } parent && parents.Contains(parent)))
                found[folder] = rule;
        }

        return found;
    }

    private static SuggestionRule? FindRule(string entry) => ExcludeFilter.NameIn(entry) is { } name
        ? SuggestionCatalog.Rules.FirstOrDefault(rule => rule.NameOf(name) is not null)
        : SuggestionCatalog.Rules.FirstOrDefault(rule => IsAtPlaceOf(rule, entry) || (rule.Neighbor is null && rule.NameOf(entry) is not null));

    private static bool IsAtPlaceOf(SuggestionRule rule, string entry) =>
        rule.Places.Any(place => string.Equals(Environment.ExpandEnvironmentVariables(place), entry, StringComparison.OrdinalIgnoreCase));
}
