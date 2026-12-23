namespace EverythingMonitor.Models;

/// <param name="UpdatesPerMinute">From the oldest minute to the current one.</param>
/// <param name="ReachesBackTo">The time of the oldest change in the journal, if there is any.</param>
internal sealed record JournalActivity(DateTime LastMinute, IReadOnlyList<int> UpdatesPerMinute, IReadOnlyList<FolderActivity> BusiestFolders, DateTime? ReachesBackTo);
