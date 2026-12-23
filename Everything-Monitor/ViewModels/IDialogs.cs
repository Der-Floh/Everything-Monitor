using EverythingMonitor.Models;

namespace EverythingMonitor.ViewModels;

internal interface IDialogs
{
    bool ConfirmExclude(IReadOnlyList<ExcludeChoice> choices);

    /// <summary>Says that Everything's exclude list is turned off, and asks whether to open the options for it.</summary>
    bool ConfirmOpenOptions();

    string? SelectFolderToExclude();

    void ShowLicenses(AboutInfo aboutInfo);

    void ShowStartError(string reason);

    void ShowMissingFolder(string path);

    /// <summary>Puts the app back in front of windows that others have opened.</summary>
    void BringToFront();
}
