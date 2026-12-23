namespace EverythingMonitor.Utils;

internal static class ByteSize
{
    public const long Megabyte = 1024 * 1024;
    public const long Gigabyte = 1024 * Megabyte;

    private const double UnitStep = 1024;
    private const double SmallestWithoutDecimals = 100;
    private static readonly string[] Units = ["B", "KB", "MB", "GB", "TB"];

    public static string Format(long bytes)
    {
        var value = (double)bytes;
        var unit = 0;
        while (Math.Abs(value) >= UnitStep && unit < Units.Length - 1)
        {
            value /= UnitStep;
            unit++;
        }

        return unit == 0 || Math.Abs(value) >= SmallestWithoutDecimals ? $"{value:0} {Units[unit]}" : $"{value:0.0} {Units[unit]}";
    }
}
