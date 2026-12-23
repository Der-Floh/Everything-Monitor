using System.Windows;

using EverythingMonitor.Models;
using EverythingMonitor.Utils;
using EverythingMonitor.ViewModels;

namespace EverythingMonitor.Views;

internal sealed class Dialogs(Window owner) : IDialogs
{
    public bool ConfirmExclude(IReadOnlyList<ExcludeChoice> choices) => new ExcludeDialog(new ExcludeQuestion(choices)) { Owner = owner }.ShowDialog() == true;

    public bool ConfirmOpenOptions() => MessageDialog.Ask(owner, new Message(
        MessageKind.Warning,
        "Everything's exclude list is turned off",
        "Nothing on the list is left out until you turn it on in Everything's options. After that, you can change it here.",
        "Open options",
        "Cancel"));

    public string? SelectFolderToExclude() => IOHelper.SelectFolder(owner, "Select the folder to exclude");

    public void ShowLicenses(AboutInfo aboutInfo) => new AboutWindow(aboutInfo) { Owner = owner }.ShowDialog();

    public void ShowStartError(string reason) => MessageDialog.Show(owner, new Message(MessageKind.Error, "Everything couldn't be started", reason));

    public void ShowMissingFolder(string path) => MessageDialog.Show(owner, new Message(MessageKind.Information, "This folder can't be opened", $"{path} doesn't exist anymore, or its drive isn't connected."));

    public void BringToFront() => owner.Activate();
}
