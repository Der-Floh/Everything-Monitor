using System.ComponentModel;
using System.Windows.Input;

using EverythingMonitor.Models;
using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

/// <summary>What to say as long as there's nothing to show from Everything.</summary>
internal sealed class ConnectionViewModel : ObservableObject
{
    private const string DownloadUrl = "https://www.voidtools.com/downloads/";
    private const string DownloadText = "Get Everything 1.5";

    private readonly IndexMonitor _monitor;
    private readonly ISettingsStore _store;
    private readonly SettingsViewModel _settings;
    private readonly IDialogs _dialogs;
    private bool _wasRead;

    public ConnectionViewModel(IndexMonitor monitor, ISettingsStore store, SettingsViewModel settings, IDialogs dialogs)
    {
        _monitor = monitor;
        _store = store;
        _settings = settings;
        _dialogs = dialogs;
        ActionCommand = new RelayCommand(Solve);
        TryAgainCommand = new RelayCommand(monitor.Reconnect);
        monitor.StateChanged += Show;
        monitor.IndexRead += _ =>
        {
            _wasRead = true;
            Show();
        };
        Show();
    }

    public ICommand ActionCommand { get; }

    public ICommand TryAgainCommand { get; }

    public bool IsReady { get; private set => Set(ref field, value); }

    /// <summary>Whether it's only a matter of time until there's something to show.</summary>
    public bool IsWaiting { get; private set => Set(ref field, value); }

    public string Title { get; private set => Set(ref field, value); } = string.Empty;

    public string Text { get; private set => Set(ref field, value); } = string.Empty;

    public string ActionText { get; private set => Set(ref field, value); } = string.Empty;

    private string? InstalledPath => EverythingLocator.FindInstalled(_store.EverythingPath);

    private void Show()
    {
        _wasRead &= _monitor.State is MonitorState.Ready or MonitorState.LoadingIndex;
        IsReady = _monitor.State == MonitorState.Ready && _wasRead;
        IsWaiting = _monitor.State is not (MonitorState.NotRunning or MonitorState.TooOld or MonitorState.Unreachable);
        (Title, Text, ActionText) = _monitor.State switch
        {
            MonitorState.Connecting => ("Looking for Everything", string.Empty, string.Empty),
            MonitorState.LoadingIndex => ("Everything is loading its index", "The numbers appear as soon as it's done.", string.Empty),
            MonitorState.Ready => ("Reading the index", "This takes a moment if it's very large.", string.Empty),
            MonitorState.TooOld => ("This Everything is too old", "Everything Monitor reads its numbers from Everything 1.5. Older versions don't offer them.", DownloadText),
            MonitorState.Unreachable when !Administrator.IsCurrentUser => ("Everything doesn't answer", "It's running, but it doesn't let the app connect. If it runs as administrator, this app has to as well, unless you have the latest version of Everything 1.5.", "Restart as administrator"),
            MonitorState.Unreachable => ("Everything doesn't answer", "It's running, but it doesn't let the app connect. Either it's an early version of Everything 1.5, or its advanced option allow_ipc_pipe is turned off.", DownloadText),
            MonitorState.NotRunning when InstalledPath is not null => ("Everything isn't running", "Everything Monitor reads its numbers from Everything 1.5. The search window can stay closed, but the program has to run in the background.", "Start Everything"),
            MonitorState.NotRunning => ("Everything isn't running", "Everything Monitor reads its numbers from Everything 1.5, which wasn't found on this PC.", DownloadText),
            _ => throw new NotSupportedException($"Unsupported state: {_monitor.State}"),
        };
    }

    private void Solve()
    {
        if (_monitor.State == MonitorState.Unreachable && !Administrator.IsCurrentUser)
            Administrator.Restart();
        else if (_monitor.State == MonitorState.NotRunning && InstalledPath is { } path)
            Start(path);
        else
            IOHelper.OpenUrl(DownloadUrl);
    }

    private void Start(string path)
    {
        try
        {
            EverythingLocator.Start(path, _settings.Instance);
        }
        catch (Win32Exception ex)
        {
            _dialogs.ShowStartError(ex.Message);
        }
    }
}
