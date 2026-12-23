using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

internal static class BusiestFolders
{
    private const int ShownFolders = 6;
    private const double ShareOfBusyFolder = 0.04;

    /// <param name="everywhere">What all drives are in.</param>
    /// <returns>The folders with the most changes in and below them, and one entry for the changes everywhere else.</returns>
    public static IReadOnlyList<FolderActivity> Find(ChangedFolder everywhere)
    {
        var smallest = everywhere.Changes.Total * ShareOfBusyFolder;
        var busiest = FolderRanking.FindLargest(everywhere.Subfolders, folder => folder.Subfolders, folder => folder.Changes.Total, smallest).Take(ShownFolders).ToList();
        var others = busiest.Aggregate(everywhere.Changes, (rest, folder) => rest - folder.Changes);
        var shown = busiest.Select(folder => new FolderActivity(folder.Path, folder.Changes));
        return others.Total > 0 ? [.. shown, new FolderActivity(null, others)] : [.. shown];
    }
}
