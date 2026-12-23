using System.Windows.Input;
using System.Windows.Shell;
using System.Windows.Threading;

using EverythingMonitor.Models;
using EverythingMonitor.Services;

namespace EverythingMonitor.ViewModels;

internal sealed class MainViewModel : ObservableObject
{
    private readonly IndexMonitor _monitor;
    private readonly ISettingsStore _store;
    private readonly ExcludeWorkViewModel _work;
    private readonly ExcludeListViewModel _excludeList;
    private readonly DispatcherTimer _liveTimer = new();
    private readonly DispatcherTimer _indexTimer = new();
    private UserSettings _settings;

    public MainViewModel(ISettingsStore store, UserSettings userSettings, AboutInfo aboutInfo, IDialogs dialogs)
    {
        _store = store;
        _settings = userSettings;
        _monitor = new IndexMonitor(store, () => _settings);

        var history = new UsageHistory();
        _monitor.Connected += history.Clear;
        _monitor.LiveValuesRead += values => history.Add(values.Usage);

        Settings = new SettingsViewModel(userSettings, aboutInfo, dialogs);
        Connection = new ConnectionViewModel(_monitor, store, Settings, dialogs);
        _work = new ExcludeWorkViewModel(_monitor, Settings, dialogs);
        var reading = new ReadingViewModel(_monitor);
        var folders = new FoldersViewModel(_monitor, _work, reading, dialogs);
        _excludeList = new ExcludeListViewModel(_monitor, _work, dialogs);
        var memory = new MemoryViewModel(_monitor, history);
        var activity = new ActivityViewModel(_monitor);
        var overview = new OverviewViewModel(_monitor, history, reading, folders, _excludeList, memory, activity);
        Pages = [overview, folders, _excludeList, memory, new FileTypesViewModel(_monitor, reading), activity, new IndexesViewModel(_monitor), new StatisticsViewModel(_monitor, dialogs)];
        CurrentPage = overview;
        overview.IsOpen = true;

        foreach (var page in Pages.Append(Settings))
            page.Opened += Open;
        Connection.PropertyChanged += (_, _) => Raise(nameof(IsPageShown));
        _work.PropertyChanged += (_, _) => Raise(nameof(TaskbarState));

        RefreshCommand = reading.RefreshCommand;
        IsPaneOpen = Settings.IsPaneOpen;
        TogglePaneCommand = new RelayCommand(TogglePane);
        CloseFloatingPaneCommand = new RelayCommand(() => IsPaneOpen &= !IsNarrow);
        Settings.Changed += ApplySettings;
        _liveTimer.Tick += async (_, _) => await _monitor.ReadLiveValuesAsync();
        _indexTimer.Tick += async (_, _) => await _monitor.ReadIndexAsync();
        UpdateTimers();
    }

    public ICommand RefreshCommand { get; }

    public ICommand TogglePaneCommand { get; }

    public ICommand CloseFloatingPaneCommand { get; }

    public IReadOnlyList<PageViewModel> Pages { get; }

    public SettingsViewModel Settings { get; }

    public ConnectionViewModel Connection { get; }

    public PageViewModel CurrentPage { get; private set => Set(ref field, value); }

    /// <summary>The settings don't need Everything.</summary>
    public bool IsPageShown => Connection.IsReady || CurrentPage == Settings;

    public TaskbarItemProgressState TaskbarState => _work.Phase == ExcludePhase.Busy ? TaskbarItemProgressState.Indeterminate : TaskbarItemProgressState.None;

    /// <summary>Whether the names of the pages don't fit next to a page. They then float above it until one is chosen.</summary>
    public bool IsNarrow
    {
        get;
        set
        {
            if (!Set(ref field, value))
                return;

            IsPaneOpen = !value && Settings.IsPaneOpen;
            Raise(nameof(IsPaneFloating));
        }
    }

    public bool IsPaneOpen
    {
        get;
        private set
        {
            if (Set(ref field, value))
                Raise(nameof(IsPaneFloating));
        }
    }

    public bool IsPaneFloating => IsPaneOpen && IsNarrow;

    /// <summary>Whether nobody can see the live values, so they aren't read.</summary>
    public bool IsMinimized
    {
        get;
        set
        {
            if (Set(ref field, value))
                UpdateTimers();
        }
    }

    public Task RunAsync() => _monitor.RunAsync();

    /// <summary>Has to be called when the user returns to the app, perhaps from Everything's options.</summary>
    public void Update()
    {
        if (_excludeList.IsOpen)
            _excludeList.ShowExcluded();
    }

    private void Open(PageViewModel page)
    {
        CurrentPage.IsOpen = false;
        CurrentPage = page;
        Raise(nameof(IsPageShown));
    }

    private void TogglePane()
    {
        IsPaneOpen = !IsPaneOpen;
        if (!IsNarrow)
            Settings.IsPaneOpen = IsPaneOpen;
    }

    private void ApplySettings()
    {
        var before = _settings;
        _settings = Settings.ToUserSettings();
        _store.Save(_settings);
        UpdateTimers();
        if (_settings.Instance != before.Instance)
            _monitor.Reconnect();
        if (_settings.SmallestFolder != before.SmallestFolder)
            _ = _monitor.ReadIndexAsync();
    }

    private void UpdateTimers()
    {
        Update(_liveTimer, _settings.LiveInterval, !IsMinimized);
        Update(_indexTimer, _settings.IndexInterval, true);
    }

    private static void Update(DispatcherTimer timer, TimeSpan interval, bool isWanted)
    {
        var isEnabled = isWanted && interval > TimeSpan.Zero;
        if (timer.IsEnabled == isEnabled && timer.Interval == interval)
            return;

        timer.Interval = interval;
        timer.IsEnabled = isEnabled;
    }
}
