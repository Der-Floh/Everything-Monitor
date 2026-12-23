using EverythingMonitor.Interop;
using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

/// <summary>The Everything that the app is connected to, for as long as the connection lasts.</summary>
internal sealed class WatchedEverything(EverythingProgram program, EverythingSession session, ISettingsStore store) : IDisposable
{
    private readonly ProcessMonitor _process = new(program.ProcessId);
    private ChangeHistory _changes = new();
    private JournalReader? _journal;
    private ulong _journalId;

    public EverythingProgram Program { get; } = program;

    public EverythingConnection Connection { get; } = new(session);

    public ExcludeList ExcludeList => field ??= new ExcludeList(Program, Connection, store, StartedAt);

    public DateTime? StartedAt => field ??= _process.StartedAt;

    /// <summary>Reads what changes all the time. This is cheap, even for a very large index.</summary>
    public async Task<LiveValues> ReadLiveValuesAsync()
    {
        var usage = _process.Read() ?? throw new EverythingUnavailableException();
        var (counts, journal) = await Connection.AskAsync(session => session.IsIndexLoaded() ? ((IndexCounts?)IndexReader.ReadCounts(session), session.ReadJournalInfo()) : (null, null));
        return new LiveValues(usage, counts, journal, journal is { } info ? await Task.Run(() => ReadActivity(info)) : null);
    }

    public void Dispose()
    {
        _journal?.Dispose();
        Connection.Dispose();
        _process.Dispose();
    }

    /// <summary>
    /// Everything ends the connection to a journal that was deleted or started anew, so it takes a new one then.
    /// Reading the same journal again would count its changes twice.
    /// </summary>
    private JournalActivity? ReadActivity(JournalInfo journal)
    {
        if (_journal is not { IsFollowing: true } || _journalId != journal.Id)
        {
            _journal?.Dispose();
            if (_journalId == journal.Id)
                _changes = new ChangeHistory();
            _journal = EverythingSession.TryConnect(Program.InstanceName) is { } session ? new JournalReader(session, journal, _changes) : null;
            _journalId = journal.Id;
        }

        return _journal is null ? null : _changes.Read(_journal.FindOldest(journal));
    }
}
