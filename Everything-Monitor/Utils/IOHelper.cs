using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;

namespace EverythingMonitor.Utils;

internal static class IOHelper
{
    public static string? SelectFolder(Window owner, string title) => FolderPicker.Show(new WindowInteropHelper(owner).Handle, title, null);

    public static void OpenFolder(string path) => Process.Start("explorer.exe", $"\"{path}\"")?.Dispose();

    public static void OpenUrl(string url) => Process.Start(url)?.Dispose();
}
