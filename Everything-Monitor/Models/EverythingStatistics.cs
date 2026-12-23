namespace EverythingMonitor.Models;

internal sealed class EverythingStatistics(string text, DateTime readAt)
{
    private const char KeyEnd = ':';
    private static readonly string[] LineBreaks = ["\r\n", "\n"];

    private readonly Dictionary<string, Dictionary<string, string>> _sections = Parse(text);

    public string Text { get; } = text;

    public DateTime ReadAt { get; } = readAt;

    public string ValueOf(string section, string key) => _sections.TryGetValue(section, out var values) && values.TryGetValue(key, out var value) ? value : string.Empty;

    /// <summary>An empty line separates the sections, and the first line of each one is its title.</summary>
    private static Dictionary<string, Dictionary<string, string>> Parse(string text)
    {
        var sections = new Dictionary<string, Dictionary<string, string>>();
        Dictionary<string, string>? section = null;
        foreach (var line in text.Split(LineBreaks, StringSplitOptions.None))
        {
            if (line.Length == 0)
                section = null;
            else if (section is null)
                sections[line] = section = [];
            else if (line.IndexOf(KeyEnd) is var end and > 0)
                section[line.Substring(0, end)] = line.Substring(end + 1).Trim();
        }

        return sections;
    }
}
