using System.Runtime.InteropServices;

using EverythingMonitor.Interop;
using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

/// <summary>Follows Everything's index journal on its own connection, because reading it never ends.</summary>
internal sealed class JournalReader : IDisposable
{
    private const ulong UnknownTime = ulong.MaxValue;
    private const int MaxStoredChanges = 200_000;
    private static readonly TimeSpan TimeStep = TimeSpan.FromMinutes(1);

    private readonly EverythingSession _session;
    private readonly ChangeHistory _history;
    private readonly object _lock = new();
    private readonly Queue<(ulong ChangeId, DateTime Time)> _timeOfChanges = new();
    private readonly Thread _thread;
    private DateTime _lastTime;

    public JournalReader(EverythingSession session, JournalInfo journal, ChangeHistory history)
    {
        _session = session;
        _history = history;
        _thread = new Thread(() => session.FollowJournal(journal.Id, FirstChangeOf(journal), JournalFields.ChangeId | JournalFields.Timestamp | JournalFields.OldPath, AddChange)) { IsBackground = true, Name = nameof(JournalReader) };
        _thread.Start();
    }

    public bool IsFollowing => _thread.IsAlive;

    /// <returns>The time of the oldest change that's still in the journal, if there is any.</returns>
    public DateTime? FindOldest(JournalInfo journal)
    {
        lock (_lock)
        {
            while (_timeOfChanges.Count > 1 && _timeOfChanges.Peek().ChangeId < journal.FirstChangeId)
                _timeOfChanges.Dequeue();
            return _timeOfChanges.Count > 0 ? _timeOfChanges.Peek().Time : null;
        }
    }

    public void Dispose()
    {
        _session.Stop();
        _session.Dispose();
    }

    /// <summary>The journal can be made very large in Everything's options, so only its newest part is read.</summary>
    private static ulong FirstChangeOf(JournalInfo journal) =>
        journal.NextChangeId - journal.FirstChangeId > MaxStoredChanges ? journal.NextChangeId - MaxStoredChanges : journal.FirstChangeId;

    private bool AddChange(IntPtr userData, in JournalChange change)
    {
        var time = change.Timestamp == UnknownTime ? DateTime.Now : DateTime.FromFileTime((long)change.Timestamp);
        if (time - _lastTime >= TimeStep)
        {
            _lastTime = time;
            lock (_lock)
                _timeOfChanges.Enqueue((change.ChangeId, time));
        }

        _history.Add(time, Marshal.PtrToStringUni(change.OldPath, (int)change.OldPathLength), CountsOf(change.Type));
        return true;
    }

    private static ChangeCounts CountsOf(JournalChangeType type) => type switch
    {
        JournalChangeType.FileCreated or JournalChangeType.FolderCreated => new ChangeCounts(1, 0, 0),
        JournalChangeType.FileDeleted or JournalChangeType.FolderDeleted => new ChangeCounts(0, 0, 1),
        _ => new ChangeCounts(0, 1, 0),
    };
}
