using System.Diagnostics;
using System.Security.Principal;
using System.Text;

using EverythingMonitor.Interop;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Services;

/// <summary>The running Everything: where it keeps its files, and how it's told what to do.</summary>
internal sealed class EverythingProgram(EverythingInstance instance)
{
    private const string ProductName = "Everything";
    private const string DatabaseLocationSetting = "db_location";
    private const int LongestPath = short.MaxValue;
    private const int CommandMilliseconds = 10_000;

    /// <summary>Keeps Everything from showing its search window, and from starting if it was closed in the meantime.</summary>
    private const string InBackground = "-no-first-instance -startup ";

    public string InstanceName { get; } = instance.Name;

    public int ProcessId { get; } = EverythingWindows.ProcessIdOf(instance);

    public string ExecutablePath => field ??= FindExecutable(ProcessId);

    /// <summary>Nothing if it's in the profile of another user.</summary>
    public string? SettingsPath => field ??= FindFile(Environment.SpecialFolder.ApplicationData, ".ini");

    /// <summary>Nothing if it's in the profile of another user.</summary>
    public string? DatabasePath
    {
        get
        {
            var folder = EverythingSettingsFile.Read(SettingsPath).ValueOf(DatabaseLocationSetting);
            return folder.Length > 0 ? Path.Combine(Environment.ExpandEnvironmentVariables(folder), FileName(".db")) : FindFile(Environment.SpecialFolder.LocalApplicationData, ".db");
        }
    }

    /// <summary>Everything only opens its pages together with a search window.</summary>
    public void Open(EverythingPage page) => Start($"-no-new-window -command {(int)page}")?.Dispose();

    public void SearchIn(string folder) => Start($"-path {CommandLine.Quote(folder)}")?.Dispose();

    /// <summary>Hands Everything a command and waits until it has taken it, which is before it has carried it out.</summary>
    public Task RunAsync(string arguments) => Task.Run(() =>
    {
        using var process = Start(InBackground + arguments);
        process?.WaitForExit(CommandMilliseconds);
    });

    private Process? Start(string arguments)
    {
        var instanceArguments = InstanceName.Length > 0 ? $"-instance {CommandLine.Quote(InstanceName)} " : string.Empty;
        return Process.Start(new ProcessStartInfo(ExecutablePath, instanceArguments + arguments) { UseShellExecute = false });
    }

    /// <param name="installedFolder">Where it is if Everything was installed. Otherwise, it's next to the program.</param>
    private string? FindFile(Environment.SpecialFolder installedFolder, string extension)
    {
        if (!EverythingWindows.UsesAppData(instance))
            return Path.Combine(Path.GetDirectoryName(ExecutablePath), FileName(extension));

        return IsFromOtherUser(ProcessId) ? null : Path.Combine(Environment.GetFolderPath(installedFolder), ProductName, FileName(extension));
    }

    private string FileName(string extension) => (InstanceName.Length > 0 ? $"{ProductName}-{InstanceName}" : ProductName) + extension;

    /// <summary>Windows doesn't tell who started a program with more rights than this app. That's most likely the same user, as administrator.</summary>
    private static bool IsFromOtherUser(int processId)
    {
        using var process = NativeMethods.OpenProcess(NativeMethods.QueryLimitedInformation, false, processId);
        if (!NativeMethods.OpenProcessToken(process, NativeMethods.QueryToken, out var token))
            return false;

        using (token)
        using (var owner = new WindowsIdentity(token.DangerousGetHandle()))
        using (var user = WindowsIdentity.GetCurrent())
            return owner.User != user.User;
    }

    private static string FindExecutable(int processId)
    {
        using var process = NativeMethods.OpenProcess(NativeMethods.QueryLimitedInformation, false, processId);
        var path = new StringBuilder(LongestPath);
        var length = path.Capacity;
        return NativeMethods.QueryFullProcessImageName(process, 0, path, ref length) ? path.ToString() : throw new EverythingUnavailableException();
    }
}
