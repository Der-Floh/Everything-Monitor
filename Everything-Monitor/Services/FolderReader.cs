using EverythingMonitor.Interop;
using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Services;

internal static class FolderReader
{
    /// <summary>A folder can be in the index twice, for example through a drive and a file list. Only one of them is returned.</summary>
    public static IReadOnlyList<IndexedFolder> ReadLargest(EverythingSession session, int smallestFolder) =>
        [.. Read(session, $"folder:descendantcount:>={smallestFolder}").GroupBy(folder => folder.Path, StringComparer.OrdinalIgnoreCase).Select(sameFolders => sameFolders.First())];

    public static IReadOnlyList<IndexedFolder> ReadNamed(EverythingSession session, IEnumerable<string> names) => Read(session, $"folder:<{string.Join("|", names.Select(name => $"wfn:\"{name}\""))}>");

    /// <returns>Nothing if there's no such folder in the index.</returns>
    public static IndexedFolder? Find(EverythingSession session, string path) =>
        Read(session, $"folder:parent:\"{FolderPath.ParentOf(path)}\" wfn:\"{FolderPath.NameOf(path)}\"").FirstOrDefault();

    private static IReadOnlyList<IndexedFolder> Read(EverythingSession session, string search)
    {
        // Everything would read a property from the disk if it isn't in the index.
        var hasSizes = session.IsIndexed(PropertyId.Size);
        PropertyId[] counts = [PropertyId.FullPath, PropertyId.DescendantFileCount, PropertyId.DescendantFolderCount];
        return session.Search(new SearchRequest(search, hasSizes ? [.. counts, PropertyId.Size] : counts), results => Enumerable.Range(0, results.Count).Select(i => new IndexedFolder(
            results.Text(i, PropertyId.FullPath),
            results.CountOf(i, PropertyId.DescendantFileCount),
            results.CountOf(i, PropertyId.DescendantFolderCount),
            hasSizes ? results.SizeOf(i) : 0)).ToList());
    }
}
