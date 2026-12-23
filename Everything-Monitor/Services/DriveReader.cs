using EverythingMonitor.Interop;
using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

internal static class DriveReader
{
    private const byte Offline = 0;
    private const byte Online = 1;

    public static IReadOnlyList<IndexedDrive> Read(EverythingSession session, IndexCost cost)
    {
        var hasSizes = session.IsIndexed(PropertyId.Size);
        PropertyId[] properties = [PropertyId.FullPath, PropertyId.VolumeLabel, PropertyId.Online, PropertyId.DateIndexed, PropertyId.DescendantFileCount, PropertyId.DescendantFolderCount];
        var request = new SearchRequest("root:", hasSizes ? [.. properties, PropertyId.Size] : properties) { FormattedProperties = [PropertyId.IndexType] };
        return session.Search(request, results => Enumerable.Range(0, results.Count).Select(i => ReadDrive(results, i, hasSizes, cost)).OrderBy(drive => drive.Path, StringComparer.OrdinalIgnoreCase).ToList());
    }

    /// <summary>When Everything last built one of its indexes, which it has to do after an entry was taken off the exclude list.</summary>
    public static DateTime? ReadLastIndexed(EverythingSession session) =>
        session.Search(new SearchRequest("root:", [PropertyId.DateIndexed]), results => Enumerable.Range(0, results.Count).Max(i => results.DateOf(i, PropertyId.DateIndexed)));

    private static IndexedDrive ReadDrive(SearchResults results, int index, bool hasSizes, IndexCost cost)
    {
        var path = results.Text(index, PropertyId.FullPath);
        var counts = new IndexCounts(results.CountOf(index, PropertyId.DescendantFileCount), results.CountOf(index, PropertyId.DescendantFolderCount));
        bool? isOnline = results.ByteOf(index, PropertyId.Online) switch
        {
            Offline => false,
            Online => true,
            _ => null,
        };
        return new IndexedDrive(
            path,
            results.Text(index, PropertyId.VolumeLabel),
            results.FormattedText(index, PropertyId.IndexType),
            isOnline,
            results.DateOf(index, PropertyId.DateIndexed),
            counts,
            hasSizes ? results.SizeOf(index) : 0,
            cost.OfFolder(path, counts.Items));
    }
}
