using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Services;

/// <summary>
/// What has changed in each folder in the last minutes. This outlasts the journal, which Everything starts anew
/// whenever it rebuilds its index. The sums are kept up to date with every change, so reading them stays cheap.
/// </summary>
internal sealed class ChangeHistory
{
    public const int ShownMinutes = 30;

    private readonly object _lock = new();
    private readonly ChangedFolder _everywhere = new(string.Empty, null);
    private readonly Dictionary<string, ChangedFolder> _folders;
    private readonly Dictionary<long, Dictionary<ChangedFolder, ChangeCounts>> _changesByMinute = [];

    public ChangeHistory()
    {
        _folders = new Dictionary<string, ChangedFolder>(StringComparer.OrdinalIgnoreCase) { [_everywhere.Path] = _everywhere };
    }

    private static long CurrentMinute => MinuteOf(DateTime.Now);

    public void Add(DateTime time, string path, ChangeCounts changes)
    {
        var minute = MinuteOf(time);
        var first = CurrentMinute - ShownMinutes + 1;
        if (minute < first)
            return;

        lock (_lock)
        {
            if (!_changesByMinute.TryGetValue(minute, out var folders))
            {
                ForgetMinutesBefore(first);
                _changesByMinute[minute] = folders = [];
            }

            var changed = FolderAt(path);
            folders.TryGetValue(changed, out var counts);
            folders[changed] = counts + changes;
            for (var folder = changed; folder is not null; folder = folder.Parent)
                folder.Changes += changes;
        }
    }

    /// <param name="reachesBackTo">The time of the oldest change in the journal, if there is any.</param>
    public JournalActivity Read(DateTime? reachesBackTo)
    {
        var last = CurrentMinute;
        var first = last - ShownMinutes + 1;
        lock (_lock)
        {
            ForgetMinutesBefore(first);
            var perMinute = Enumerable.Range(0, ShownMinutes).Select(i => _changesByMinute.TryGetValue(first + i, out var folders) ? folders.Values.Sum(counts => counts.Total) : 0);
            return new JournalActivity(new DateTime(last * TimeSpan.TicksPerMinute), [.. perMinute], BusiestFolders.Find(_everywhere), reachesBackTo);
        }
    }

    private static long MinuteOf(DateTime time) => time.Ticks / TimeSpan.TicksPerMinute;

    private ChangedFolder FolderAt(string path)
    {
        if (_folders.TryGetValue(path, out var known))
            return known;

        var parent = FolderAt(FolderPath.ParentOf(path) ?? _everywhere.Path);
        var folder = new ChangedFolder(path, parent);
        parent.Subfolders.Add(folder);
        return _folders[path] = folder;
    }

    private void ForgetMinutesBefore(long first)
    {
        foreach (var minute in _changesByMinute.Keys.Where(minute => minute < first).ToList())
        {
            foreach (var entry in _changesByMinute[minute])
                Forget(entry.Key, entry.Value);
            _changesByMinute.Remove(minute);
        }
    }

    private void Forget(ChangedFolder changed, ChangeCounts changes)
    {
        for (var folder = changed; folder is not null; folder = folder.Parent)
        {
            folder.Changes -= changes;
            if (folder.Changes.Total == 0 && folder.Parent is { } parent)
            {
                parent.Subfolders.Remove(folder);
                _folders.Remove(folder.Path);
            }
        }
    }
}
