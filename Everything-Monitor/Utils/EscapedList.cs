using System.Text;

namespace EverythingMonitor.Utils;

/// <summary>A list the way Everything writes it: with commas in between, and with quotes around entries that need them.</summary>
internal static class EscapedList
{
    private const char Separator = ',';
    private const char Quote = '"';
    private const char Escape = '\\';
    private static readonly char[] CharsRequiringQuotes = [Separator, Quote];

    public static string Join(IEnumerable<string> entries) => string.Join(Separator.ToString(), entries.Select(entry =>
        entry.IndexOfAny(CharsRequiringQuotes) < 0 ? entry : $"\"{entry.Replace(@"\", @"\\").Replace("\"", @"\""")}\""));

    public static IReadOnlyList<string> Parse(string text)
    {
        List<string> entries = [];
        var entry = new StringBuilder();
        var isQuoted = false;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == Quote)
                isQuoted = !isQuoted;
            else if (text[i] == Separator && !isQuoted)
                AddEntry();
            else
                entry.Append(isQuoted && text[i] == Escape && i + 1 < text.Length ? text[++i] : text[i]);
        }

        AddEntry();
        return entries;

        void AddEntry()
        {
            if (entry.Length > 0)
                entries.Add(entry.ToString());
            entry.Clear();
        }
    }
}
