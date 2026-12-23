using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

internal interface ISettingsStore
{
    /// <summary>Where Everything was running last, or an empty text.</summary>
    string EverythingPath { get; set; }

    UnsavedExcludeList? UnsavedExcludeList { get; set; }

    UserSettings Load();

    void Save(UserSettings settings);
}
