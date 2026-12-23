using EverythingMonitor.Interop;
using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Services;

internal sealed class SuggestionFinder(EverythingSession session, IReadOnlyList<IndexedFolder> largestFolders, IndexCost cost)
{
    private const string UnknownVariable = "%";

    private readonly Dictionary<string, IndexedFolder> _largestFolders = largestFolders.ToDictionary(folder => folder.Path, StringComparer.OrdinalIgnoreCase);

    private readonly ILookup<string, IndexedFolder> _namedFolders =
        FolderReader.ReadNamed(session, SuggestionCatalog.Rules.SelectMany(rule => rule.Names)).ToLookup(folder => FolderPath.NameOf(folder.Path), StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Suggestion> Find(int smallestFolder)
    {
        var matches = SuggestionCatalog.Rules.SelectMany(rule => FindAtPlaces(rule).Concat(FindByName(rule)).Select(folder => new Match(rule, folder)));
        return
        [
            .. WithoutNested(matches)
                .GroupBy(match => match.Rule, match => match.Folder)
                .Select(group => ToSuggestion(group.Key, [.. group]))
                .Where(suggestion => suggestion.Items >= smallestFolder)
                .OrderByDescending(suggestion => suggestion.Memory),
        ];
    }

    public static HashSet<string> FindParentsOf(EverythingSession session, NeighborFile neighbor)
    {
        var folders = session.Search(new SearchRequest("file:" + neighbor.Search, PropertyId.Path), results => Enumerable.Range(0, results.Count).Select(i => results.Text(i, PropertyId.Path)).ToList());
        return new HashSet<string>(folders.Select(folder => FolderPath.SelfAndParentsOf(folder).ElementAtOrDefault(neighbor.FoldersUp)).OfType<string>(), StringComparer.OrdinalIgnoreCase);
    }

    private IEnumerable<IndexedFolder> FindAtPlaces(SuggestionRule rule) => rule.Places
        .Select(Environment.ExpandEnvironmentVariables)
        .Where(place => !place.StartsWith(UnknownVariable, StringComparison.Ordinal))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Where(_largestFolders.ContainsKey)
        .Select(place => _largestFolders[place]);

    private IEnumerable<IndexedFolder> FindByName(SuggestionRule rule)
    {
        var folders = rule.Names.SelectMany(name => _namedFolders[name]).ToList();
        if (rule.Neighbor is null || folders.Count == 0)
            return folders;

        var parents = FindParentsOf(session, rule.Neighbor);
        return folders.Where(folder => FolderPath.ParentOf(folder.Path) is { } parent && parents.Contains(parent));
    }

    /// <summary>Leaves out folders inside of others that were found, so nothing is counted twice.</summary>
    private static IEnumerable<Match> WithoutNested(IEnumerable<Match> matches)
    {
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var match in matches.OrderBy(match => match.Folder.Path.Length))
        {
            if (!FolderPath.SelfAndParentsOf(match.Folder.Path).Any(found.Contains) && found.Add(match.Folder.Path))
                yield return match;
        }
    }

    private Suggestion ToSuggestion(SuggestionRule rule, IReadOnlyList<IndexedFolder> folders)
    {
        string[] paths = [.. folders.OrderByDescending(folder => folder.Items).Select(folder => folder.Path)];
        return new Suggestion(rule, EntriesFor(rule, paths), paths, folders.Sum(folder => folder.Items + 1), folders.Sum(folder => cost.OfFolder(folder.Path, folder.Items + 1)));
    }

    /// <summary>What to add to the exclude list. A name that says enough becomes a filter, so it also covers folders that don't exist yet.</summary>
    private static IReadOnlyList<string> EntriesFor(SuggestionRule rule, IReadOnlyList<string> paths) => rule.Neighbor is null
        ? [.. paths.Select(path => rule.NameOf(path) is { } name ? ExcludeFilter.ForName(name) : path).Distinct(StringComparer.OrdinalIgnoreCase)]
        : paths;

    private readonly record struct Match(SuggestionRule Rule, IndexedFolder Folder);
}
