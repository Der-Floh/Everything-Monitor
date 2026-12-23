using EverythingMonitor.Interop;
using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

/// <summary>
/// Reads the values that Everything only shows in its Statistics window. Everything goes through its whole index to
/// fill that window, so this isn't something to do on a timer.
/// </summary>
internal static class StatisticsReader
{
    private const string FirstSection = "Database";
    private static readonly TimeSpan LongestWait = TimeSpan.FromMinutes(1);
    private static readonly TimeSpan CheckInterval = TimeSpan.FromMilliseconds(200);

    /// <returns>Nothing if the window didn't open or couldn't be read.</returns>
    public static async Task<EverythingStatistics?> ReadAsync(EverythingProgram program)
    {
        var openWindows = EverythingWindows.FindVisible(program.ProcessId);
        program.Open(EverythingPage.Statistics);

        string? text = null;
        for (var giveUpAt = DateTime.Now + LongestWait; text is null && DateTime.Now < giveUpAt;)
        {
            await Task.Delay(CheckInterval);
            text = await Task.Run(() => EverythingWindows.FindTextWindows(program.ProcessId).Select(EverythingWindows.ReadText).FirstOrDefault(IsStatistics));
        }

        foreach (var window in EverythingWindows.FindVisible(program.ProcessId).Except(openWindows))
            EverythingWindows.Close(window);
        return text is null ? null : new EverythingStatistics(text, DateTime.Now);
    }

    private static bool IsStatistics(string? text) => text?.StartsWith(FirstSection, StringComparison.Ordinal) == true;
}
