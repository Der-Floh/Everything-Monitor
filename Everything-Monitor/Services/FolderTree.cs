using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Services;

internal static class FolderTree
{
    /// <summary>From this share on, a folder's only large subfolder stands for the folder itself.</summary>
    private const double ShareOfOnlyChild = 0.9;

    /// <returns>The drives, each with the folders below it.</returns>
    public static IReadOnlyList<FolderNode> Build(IReadOnlyList<IndexedFolder> folders, IndexCost cost, IReadOnlyList<Suggestion> suggestions)
    {
        var suggestionOf = suggestions.SelectMany(suggestion => suggestion.Paths.Select(path => (path, suggestion))).ToDictionary(entry => entry.path, entry => entry.suggestion, StringComparer.OrdinalIgnoreCase);
        var listed = new HashSet<string>(folders.Select(folder => folder.Path), StringComparer.OrdinalIgnoreCase);
        var childrenOf = folders.ToLookup(folder => FolderPath.ParentOf(folder.Path) is { } parent && listed.Contains(parent) ? parent : string.Empty, StringComparer.OrdinalIgnoreCase);

        return [.. childrenOf[string.Empty].OrderByDescending(drive => drive.Items).Select(drive => AddFolder(drive.Path, drive, null))];

        FolderNode AddFolder(string name, IndexedFolder folder, FolderNode? parent)
        {
            var children = childrenOf[folder.Path].OrderByDescending(child => child.Items).ToList();
            var isStandIn = parent is not null && children.Count == 1 && children[0].Items >= folder.Items * ShareOfOnlyChild && !suggestionOf.ContainsKey(folder.Path);
            if (isStandIn)
                return AddFolder(FolderPath.Combine(name, FolderPath.NameOf(children[0].Path)), children[0], parent);

            suggestionOf.TryGetValue(folder.Path, out var suggestion);
            var node = new FolderNode(name, folder, cost.OfFolder(folder.Path, folder.Items), parent) { Suggestion = suggestion };
            foreach (var child in children)
                node.AddChild(AddFolder(FolderPath.NameOf(child.Path), child, node));
            return node;
        }
    }
}
