using System.Runtime.CompilerServices;
using System.Windows.Input;

using EverythingMonitor.Models;
using EverythingMonitor.Services;
using EverythingMonitor.Utils;

namespace EverythingMonitor.ViewModels;

internal sealed class SettingsViewModel : PageViewModel
{
    private static readonly InstanceChoice StandardInstance = new(false, string.Empty);

    public SettingsViewModel(UserSettings settings, AboutInfo aboutInfo, IDialogs dialogs) : base("Settings", "\uE713")
    {
        Instance = settings.Instance;
        AsksBeforeExcluding = settings.AsksBeforeExcluding;
        LiveInterval = settings.LiveInterval;
        IndexInterval = settings.IndexInterval;
        SmallestFolder = settings.SmallestFolder;
        ScalePercent = settings.ScalePercent;
        IsPaneOpen = settings.IsPaneOpen;

        VersionText = $"Everything Monitor {aboutInfo.AppVersion}";
        ShowLicensesCommand = new RelayCommand(() => dialogs.ShowLicenses(aboutInfo));
        OpenProjectCommand = new RelayCommand(() => IOHelper.OpenUrl(AboutInfo.ProjectUrl));
        Opened += _ => Instances = FindInstances();
        Instances = FindInstances();
    }

    public event Action? Changed;

    public ICommand ShowLicensesCommand { get; }

    public ICommand OpenProjectCommand { get; }

    public string VersionText { get; }

    /// <summary>The instances that are running, and the chosen one even if it isn't.</summary>
    public IReadOnlyList<Option<InstanceChoice>> Instances { get; private set => Set(ref field, value); }

    public IReadOnlyList<Option<TimeSpan>> LiveIntervals { get; } =
    [
        new("Every 500 milliseconds", TimeSpan.FromMilliseconds(500)),
        new("Every second", TimeSpan.FromSeconds(1)),
        new("Every 2 seconds", TimeSpan.FromSeconds(2)),
        new("Every 10 seconds", TimeSpan.FromSeconds(10)),
        new("Every minute", TimeSpan.FromMinutes(1)),
        new("Off", TimeSpan.Zero),
    ];

    public IReadOnlyList<Option<TimeSpan>> IndexIntervals { get; } =
    [
        new("At startup and when I click Refresh", TimeSpan.Zero),
        new("Every 10 minutes", TimeSpan.FromMinutes(10)),
        new("Every hour", TimeSpan.FromHours(1)),
    ];

    public IReadOnlyList<Option<int>> SmallestFolders { get; } = [.. new[] { 100, 1_000, 10_000 }.Select(count => new Option<int>(Texts.Items(count), count))];

    public IReadOnlyList<Option<int>> Scales { get; } = [.. UserSettings.ScalePercents.Select(percent => new Option<int>(percent == UserSettings.DefaultScalePercent ? $"{percent / 100d:P0} (default)" : $"{percent / 100d:P0}", percent))];

    public InstanceChoice Instance { get; set => ChangeSetting(ref field, value ?? field); }

    public bool AsksBeforeExcluding { get; set => ChangeSetting(ref field, value); }

    public TimeSpan LiveInterval { get; set => ChangeSetting(ref field, value); }

    public TimeSpan IndexInterval { get; set => ChangeSetting(ref field, value); }

    public int SmallestFolder { get; set => ChangeSetting(ref field, value); }

    public int ScalePercent { get; set => ChangeSetting(ref field, value); }

    public bool IsPaneOpen { get; set => ChangeSetting(ref field, value); }

    public UserSettings ToUserSettings() => new(Instance, AsksBeforeExcluding, LiveInterval, IndexInterval, SmallestFolder, ScalePercent, IsPaneOpen);

    private IReadOnlyList<Option<InstanceChoice>> FindInstances() =>
    [
        new("Find it automatically", InstanceChoice.Automatic),
        .. EverythingLocator.FindInstanceNames().Select(name => new InstanceChoice(false, name)).Prepend(StandardInstance).Append(Instance).Where(choice => !choice.IsAutomatic).Distinct()
            .Select(choice => new Option<InstanceChoice>(choice == StandardInstance ? "Standard" : choice.Name, choice)),
    ];

    private void ChangeSetting<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
    {
        if (Set(ref field, value, propertyName))
            Changed?.Invoke();
    }
}
