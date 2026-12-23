using System.Configuration;

using EverythingMonitor.Models;
using EverythingMonitor.Properties;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Services;

/// <summary>
/// Reads and writes the per-user settings. Settings carry over to new versions, and a corrupt settings file is
/// replaced with the defaults instead of keeping the app from starting.
/// </summary>
internal sealed class SettingsStore(Settings settings) : ISettingsStore
{
    private static readonly string SectionName = "userSettings/" + typeof(Settings).FullName;

    public string EverythingPath
    {
        get => settings.EverythingPath ?? string.Empty;
        set
        {
            settings.EverythingPath = value;
            IgnoreFileErrors(settings.Save);
        }
    }

    public UnsavedExcludeList? UnsavedExcludeList
    {
        get => settings.UnsavedExcludesSentAt == 0
            ? null
            : new UnsavedExcludeList(settings.UnsavedExcludesInstance ?? string.Empty, new DateTime(settings.UnsavedExcludesSentAt, DateTimeKind.Utc), EscapedList.Parse(settings.UnsavedExcludes ?? string.Empty));
        set
        {
            settings.UnsavedExcludesInstance = value?.InstanceName ?? string.Empty;
            settings.UnsavedExcludesSentAt = value?.SentAt.Ticks ?? 0;
            settings.UnsavedExcludes = EscapedList.Join(value?.Entries ?? []);
            IgnoreFileErrors(settings.Save);
        }
    }

    public UserSettings Load()
    {
        DeleteUnreadableFile();
        UpgradeOnce();
        return new UserSettings(
            new InstanceChoice(settings.FindInstance, settings.InstanceName ?? string.Empty),
            settings.AskBeforeExcluding,
            TimeSpan.FromSeconds(Math.Max(0, settings.LiveSeconds)),
            TimeSpan.FromMinutes(Math.Max(0, settings.IndexMinutes)),
            Math.Max(1, settings.SmallestFolder),
            UserSettings.ScalePercents.Contains(settings.ScalePercent) ? settings.ScalePercent : UserSettings.DefaultScalePercent,
            settings.IsPaneOpen);
    }

    public void Save(UserSettings userSettings)
    {
        settings.FindInstance = userSettings.Instance.IsAutomatic;
        settings.InstanceName = userSettings.Instance.Name;
        settings.AskBeforeExcluding = userSettings.AsksBeforeExcluding;
        settings.LiveSeconds = userSettings.LiveInterval.TotalSeconds;
        settings.IndexMinutes = (int)userSettings.IndexInterval.TotalMinutes;
        settings.SmallestFolder = userSettings.SmallestFolder;
        settings.ScalePercent = userSettings.ScalePercent;
        settings.IsPaneOpen = userSettings.IsPaneOpen;
        IgnoreFileErrors(settings.Save);
    }

    /// <summary>
    /// Has to come before the first access to the settings: once that has failed, every later one fails as well until
    /// the app is restarted, even without the file.
    /// </summary>
    private static void DeleteUnreadableFile()
    {
        try
        {
            var configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.PerUserRoamingAndLocal);
            var isUnreadable = configuration.HasFile && configuration.GetSection(SectionName) is null;
            if (isUnreadable)
                FileHelper.TryDelete(configuration.FilePath);
        }
        catch (ConfigurationErrorsException ex)
        {
            FileHelper.TryDelete(ex.Filename);
        }
    }

    private void UpgradeOnce()
    {
        if (!settings.UpgradeRequired)
            return;

        IgnoreFileErrors(settings.Upgrade);
        settings.UpgradeRequired = false;
        IgnoreFileErrors(settings.Save);
    }

    private static void IgnoreFileErrors(Action access)
    {
        try
        {
            access();
        }
        catch (ConfigurationErrorsException)
        {
            // Losing a preference must not interrupt the user's work.
        }
    }
}
