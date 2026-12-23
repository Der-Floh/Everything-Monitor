namespace EverythingMonitor.Models;

/// <param name="LiveInterval">How often memory, CPU, item count and activity are read. Zero for never.</param>
/// <param name="IndexInterval">How often folders and file types are read. Zero for only at startup.</param>
/// <param name="SmallestFolder">The number of items from which on a folder is listed.</param>
/// <param name="ScalePercent">How large text and controls are, one of the <see cref="ScalePercents"/>.</param>
internal sealed record UserSettings(InstanceChoice Instance, bool AsksBeforeExcluding, TimeSpan LiveInterval, TimeSpan IndexInterval, int SmallestFolder, int ScalePercent, bool IsPaneOpen)
{
    public const int DefaultScalePercent = 100;

    public static IReadOnlyList<int> ScalePercents { get; } = [80, 90, DefaultScalePercent, 110, 125, 150, 175, 200];
}
