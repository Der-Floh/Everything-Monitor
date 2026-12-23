using System.ComponentModel;
using System.Diagnostics;
using System.Security.Principal;
using System.Windows;

namespace EverythingMonitor.Utils;

internal static class Administrator
{
    private const string RunAsAdministrator = "runas";

    public static bool IsCurrentUser { get; } = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);

    /// <summary>Starts the app again with administrator rights, unless the user declines that.</summary>
    public static void Restart()
    {
        try
        {
            Process.Start(new ProcessStartInfo(typeof(Administrator).Assembly.Location) { Verb = RunAsAdministrator })?.Dispose();
            Application.Current.Shutdown();
        }
        catch (Win32Exception) { }
    }
}
