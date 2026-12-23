using System.Diagnostics;

using EverythingMonitor.Interop;
using EverythingMonitor.Models;

using Microsoft.Win32;

namespace EverythingMonitor.Services;

internal static class EverythingLocator
{
    private const string UninstallKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";
    private const string ProductName = "Everything";
    private const string IconValue = "DisplayIcon";
    private const string StartInBackground = "-startup";

    private static readonly Version FirstSupportedVersion = new(1, 5);

    public static IReadOnlyList<string> FindInstanceNames() => [.. SupportedOf(EverythingWindows.FindInstances()).Select(instance => instance.Name)];

    public static EverythingLookup Find(InstanceChoice choice)
    {
        var instances = EverythingWindows.FindInstances();
        var chosen = SupportedOf(instances).Where(instance => choice.Includes(instance.Name)).ToList();
        foreach (var instance in chosen)
        {
            if (EverythingSession.TryConnect(instance.Name) is { } session)
                return new EverythingLookup(new EverythingProgram(instance), session, MonitorState.Connecting);
        }

        return new EverythingLookup(null, null, chosen.Count > 0 ? MonitorState.Unreachable : instances.Any(IsTooOld) ? MonitorState.TooOld : MonitorState.NotRunning);
    }

    /// <returns>Nothing if there's no Everything on this PC.</returns>
    public static string? FindInstalled(string lastPath) => FindInstalledPaths().Prepend(lastPath).FirstOrDefault(File.Exists);

    public static void Start(string executablePath, InstanceChoice choice)
    {
        var instance = choice is { IsAutomatic: false, Name.Length: > 0 } ? $"-instance \"{choice.Name}\" " : string.Empty;
        Process.Start(new ProcessStartInfo(executablePath, instance + StartInBackground) { UseShellExecute = false })?.Dispose();
    }

    private static IEnumerable<EverythingInstance> SupportedOf(IEnumerable<EverythingInstance> instances) =>
        instances.Where(instance => !IsTooOld(instance)).OrderBy(instance => instance.Name, StringComparer.OrdinalIgnoreCase);

    private static bool IsTooOld(EverythingInstance instance) => EverythingWindows.VersionOf(instance) is { } version && version < FirstSupportedVersion;

    private static IEnumerable<string> FindInstalledPaths() =>
        from hive in new[] { RegistryHive.LocalMachine, RegistryHive.CurrentUser }
        from view in new[] { RegistryView.Registry64, RegistryView.Registry32 }
        from path in ReadUninstallEntries(hive, view)
        select path;

    private static IReadOnlyList<string> ReadUninstallEntries(RegistryHive hive, RegistryView view)
    {
        using var root = RegistryKey.OpenBaseKey(hive, view);
        using var programs = root.OpenSubKey(UninstallKey);
        List<string> paths = [];
        foreach (var name in programs?.GetSubKeyNames().Where(name => name.StartsWith(ProductName, StringComparison.OrdinalIgnoreCase)).Reverse() ?? [])
        {
            using var program = programs!.OpenSubKey(name);
            if (program?.GetValue(IconValue) is string path)
                paths.Add(path);
        }

        return paths;
    }
}
