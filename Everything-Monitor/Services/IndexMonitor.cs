using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

/// <summary>Stays connected to Everything and reads what the pages show.</summary>
internal sealed class IndexMonitor(ISettingsStore store, Func<UserSettings> settings)
{
    private static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan LoadingInterval = TimeSpan.FromMilliseconds(500);

    private TaskCompletionSource<bool> _connectionEnded = new();
    private bool _isReadingLiveValues;

    public event Action? StateChanged;

    /// <summary>Raised for every new connection, before anything is read from it.</summary>
    public event Action? Connected;

    public event Action<IndexSnapshot>? IndexRead;

    public event Action<LiveValues>? LiveValuesRead;

    public MonitorState State { get; private set => ChangeState(ref field, value); }

    public bool IsReadingIndex { get; private set => ChangeState(ref field, value); }

    public int SmallestFolder => settings().SmallestFolder;

    /// <summary>Only there while <see cref="State"/> is <see cref="MonitorState.LoadingIndex"/> or <see cref="MonitorState.Ready"/>.</summary>
    public WatchedEverything? Everything { get; private set; }

    /// <summary>Connects to Everything, and does it again whenever the connection has ended.</summary>
    public async Task RunAsync()
    {
        var wasUnreachable = false;
        while (true)
        {
            _connectionEnded = new TaskCompletionSource<bool>();
            var lookup = await Task.Run(() => EverythingLocator.Find(settings().Instance));
            if (lookup is { Program: { } program, Session: { } session })
                await WatchAsync(program, session);
            else
            {
                // While it starts, Everything can already be found a moment before it takes connections.
                var isUnreachable = lookup.State == MonitorState.Unreachable;
                if (!isUnreachable || wasUnreachable)
                    State = lookup.State;
                wasUnreachable = isUnreachable;
                await Task.WhenAny(_connectionEnded.Task, Task.Delay(RetryInterval));
            }
        }
    }

    /// <summary>Looks for Everything right away, for example because the settings now name another one.</summary>
    public void Reconnect() => _connectionEnded.TrySetResult(true);

    public async Task ReadIndexAsync()
    {
        if (State != MonitorState.Ready || IsReadingIndex || Everything is not { } everything)
            return;

        IsReadingIndex = true;
        try
        {
            IndexRead?.Invoke(await everything.Connection.AskAsync(session => IndexReader.Read(session, SmallestFolder)));
        }
        catch (EverythingUnavailableException)
        {
            Reconnect();
        }
        finally
        {
            IsReadingIndex = false;
        }
    }

    /// <returns>Nothing if there's no such folder in the index, or no connection to it.</returns>
    public Task<IndexedFolder?> FindFolderAsync(string path) => TryAskAsync(session => FolderReader.Find(session, path));

    /// <returns>Nothing without a connection.</returns>
    public async Task<T?> TryAskAsync<T>(Func<EverythingSession, T?> question) where T : class
    {
        try
        {
            return Everything is { } everything ? await everything.Connection.AskAsync(question) : null;
        }
        catch (EverythingUnavailableException)
        {
            Reconnect();
            return null;
        }
    }

    public async Task ReadLiveValuesAsync()
    {
        if (State != MonitorState.Ready || _isReadingLiveValues || Everything is not { } everything)
            return;

        _isReadingLiveValues = true;
        try
        {
            LiveValuesRead?.Invoke(await everything.ReadLiveValuesAsync());
        }
        catch (EverythingUnavailableException)
        {
            Reconnect();
        }
        finally
        {
            _isReadingLiveValues = false;
        }
    }

    private async Task WatchAsync(EverythingProgram program, EverythingSession session)
    {
        using (Everything = new WatchedEverything(program, session, store))
        {
            try
            {
                Connected?.Invoke();
                store.EverythingPath = program.ExecutablePath;
                while (!await Everything.Connection.AskAsync(connected => connected.IsIndexLoaded()))
                {
                    State = MonitorState.LoadingIndex;
                    await Task.Delay(LoadingInterval);
                }

                State = MonitorState.Ready;
                await ReadLiveValuesAsync();
                await ReadIndexAsync();
                await _connectionEnded.Task;
            }
            catch (EverythingUnavailableException) { }
        }

        Everything = null;
    }

    private void ChangeState<T>(ref T field, T value)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        StateChanged?.Invoke();
    }
}
