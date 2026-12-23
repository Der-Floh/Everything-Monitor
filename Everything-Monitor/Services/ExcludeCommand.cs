using System.Text;

namespace EverythingMonitor.Services;

/// <summary>
/// Builds the command line arguments that change Everything's exclude list. Windows limits the length of a command line
/// and Everything would cut the rest off in the middle of a path, so a long list takes several commands.
/// </summary>
internal static class ExcludeCommand
{
    private const string AddSwitch = "-add-exclude-folder";
    private const string ReplaceSwitch = "-exclude-folders";
    private const int LongestList = 30_000;
    private const char Separator = ';';

    /// <summary>Everything also takes a comma for the end of an entry.</summary>
    private static readonly char[] CharsRequiringQuotes = [Separator, ',', '"'];

    public static IEnumerable<string> ToAdd(IEnumerable<string> entries) => Split(entries).Select(list => ToArguments(AddSwitch, list));

    /// <param name="entries">The complete new list, which can be empty.</param>
    public static IEnumerable<string> ToReplace(IEnumerable<string> entries) =>
        Split(entries).DefaultIfEmpty(string.Empty).Select((list, index) => ToArguments(index == 0 ? ReplaceSwitch : AddSwitch, list));

    private static string ToArguments(string commandSwitch, string list) => $"{commandSwitch} \"{list}\"";

    private static IEnumerable<string> Split(IEnumerable<string> entries)
    {
        var list = new StringBuilder();
        foreach (var entry in entries.Select(Escape))
        {
            if (list.Length > 0 && list.Length + entry.Length > LongestList)
            {
                yield return list.ToString();
                list.Clear();
            }

            if (list.Length > 0)
                list.Append(Separator);
            list.Append(entry);
        }

        if (list.Length > 0)
            yield return list.ToString();
    }

    /// <summary>Everything reads three quotes in a row as one that belongs to the text. Between such quotes, a backslash has to be doubled.</summary>
    private static string Escape(string entry) => entry.IndexOfAny(CharsRequiringQuotes) < 0 ? entry : $"\"\"\"{entry.Replace(@"\", @"\\").Replace("\"", @"\""")}\"\"\"";
}
