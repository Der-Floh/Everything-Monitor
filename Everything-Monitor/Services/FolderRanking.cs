namespace EverythingMonitor.Services;

internal static class FolderRanking
{
    private const double ShareOfLargeSubfolders = 0.45;

    /// <summary>
    /// Finds the folders that matter, without the folders they're in: a folder gives way to its large subfolders if
    /// those hold a good part of it.
    /// </summary>
    /// <param name="smallest">The weight from which on a folder counts as large.</param>
    /// <param name="isWhole">Whether a folder should be kept as it is.</param>
    public static IReadOnlyList<T> FindLargest<T>(IEnumerable<T> roots, Func<T, IEnumerable<T>> subfoldersOf, Func<T, long> weightOf, double smallest, Func<T, bool>? isWhole = null)
    {
        return [.. roots.SelectMany(Largest).OrderByDescending(weightOf)];

        IEnumerable<T> Largest(T folder)
        {
            if (weightOf(folder) < smallest)
                return [];

            var largeSubfolders = isWhole?.Invoke(folder) == true ? [] : subfoldersOf(folder).Where(subfolder => weightOf(subfolder) >= smallest).ToList();
            return largeSubfolders.Count > 0 && largeSubfolders.Sum(weightOf) >= weightOf(folder) * ShareOfLargeSubfolders ? largeSubfolders.SelectMany(Largest) : [folder];
        }
    }
}
