using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

internal static class IndexReader
{
    private const double ShareOfLargeFolder = 0.004;

    public static IndexCounts ReadCounts(EverythingSession session) =>
        session.Search(new SearchRequest(string.Empty) { ResultCount = 0 }, results => new IndexCounts(results.FileCount, results.FolderCount));

    public static IndexSnapshot Read(EverythingSession session, int smallestFolder)
    {
        var counts = ReadCounts(session);
        var cost = new IndexSampler(PropertyReader.Read(session)).Read(session, counts);
        var indexes = DriveReader.Read(session, cost);
        var folders = WithSmallDrives(FolderReader.ReadLargest(session, smallestFolder), indexes);
        var suggestions = new SuggestionFinder(session, folders, cost).Find(smallestFolder);
        var drives = FolderTree.Build(folders, cost, suggestions);
        var largest = FolderRanking.FindLargest(drives, folder => folder.Children, folder => folder.Items, counts.Items * ShareOfLargeFolder, folder => folder.Suggestion is not null);
        return new IndexSnapshot(DateTime.Now, counts, cost, indexes, drives, largest, suggestions, FileTypeReader.ReadMostCommon(session, cost));
    }

    private static IReadOnlyList<IndexedFolder> WithSmallDrives(IReadOnlyList<IndexedFolder> folders, IReadOnlyList<IndexedDrive> drives)
    {
        var listed = new HashSet<string>(folders.Select(folder => folder.Path), StringComparer.OrdinalIgnoreCase);
        return [.. folders, .. drives.Where(drive => !listed.Contains(drive.Path)).Select(drive => new IndexedFolder(drive.Path, drive.Counts.Files, drive.Counts.Folders, drive.Size))];
    }
}
