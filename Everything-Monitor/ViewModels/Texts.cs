using System.Globalization;

namespace EverythingMonitor.ViewModels;

/// <summary>Numbers and times in the user's format, with English words.</summary>
internal static class Texts
{
    private const int DaysWithName = 6;
    private const double SmallestShare = 0.001;

    public static string Number(long number) => number.ToString("N0");

    public static string Percent(double share) => share is > 0 and < SmallestShare ? $"< {SmallestShare:P1}" : $"{share:P1}";

    public static string Items(long count) => Count(count, "item", "items");

    public static string Count(long count, string one, string many) => $"{count:N0} {(count == 1 ? one : many)}";

    /// <summary>For example "today at 14:06" or "14 December at 19:32", to be used within a sentence.</summary>
    public static string Moment(DateTime time) => $"{Day(time)} at {time:t}";

    /// <summary>The same with a capital letter, for a moment that stands alone.</summary>
    public static string SingleMoment(DateTime time)
    {
        var text = Moment(time);
        return char.ToUpperInvariant(text[0]) + text.Substring(1);
    }

    private static string Day(DateTime time) => (DateTime.Today - time.Date).Days switch
    {
        0 => "today",
        1 => "yesterday",
        > 1 and <= DaysWithName => time.ToString("dddd", CultureInfo.InvariantCulture),
        _ when time.Year == DateTime.Today.Year => time.ToString("d MMMM", CultureInfo.InvariantCulture),
        _ => time.ToString("d MMMM yyyy", CultureInfo.InvariantCulture),
    };
}
