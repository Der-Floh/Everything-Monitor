using System.Globalization;

namespace EverythingMonitor.Utils;

/// <summary>Makes the values of Everything's Statistics window easier to read.</summary>
internal static class StatisticsValue
{
    private const string SecondsUnit = " seconds";
    private const string Missing = "–";
    private static readonly string[] ClockFormats = [@"mm\:ss", @"h\:mm\:ss", @"hh\:mm\:ss"];

    /// <param name="text">Either like "0.004580 seconds" or like "02:16".</param>
    public static string Duration(string text)
    {
        if (TryReadSeconds(text, out var seconds))
            return Format(TimeSpan.FromSeconds(seconds), seconds);

        return TimeSpan.TryParseExact(text, ClockFormats, CultureInfo.InvariantCulture, out var time) ? Format(time, time.TotalSeconds) : OrMissing(text);
    }

    /// <param name="text">A date and time in the format of Windows.</param>
    public static string Moment(string text, Func<DateTime, string> format) => DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var time) ? format(time) : OrMissing(text);

    public static string OrMissing(string text) => text.Length > 0 ? text : Missing;

    private static bool TryReadSeconds(string text, out double seconds)
    {
        seconds = 0;
        return text.EndsWith(SecondsUnit, StringComparison.Ordinal)
            && double.TryParse(text.Substring(0, text.Length - SecondsUnit.Length).Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out seconds);
    }

    private static string Format(TimeSpan time, double seconds) => seconds switch
    {
        0 => "0 s",
        < 0.00001 => $"< {0.01:0.00} ms",
        < 0.001 => $"{seconds * 1000:0.00} ms",
        < 0.01 => $"{seconds * 1000:0.0} ms",
        < 1 => $"{seconds * 1000:0} ms",
        < 10 => $"{seconds:0.0} s",
        < 60 => $"{seconds:0} s",
        < 3600 => $"{time.Minutes} min {time.Seconds} s",
        _ => $"{(int)time.TotalHours:N0} h {time.Minutes} min",
    };
}
