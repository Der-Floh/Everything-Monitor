using System.Text;

namespace EverythingMonitor.Services;

/// <summary>The file in which Everything keeps its options. Everything only writes it when it closes or when its options are confirmed.</summary>
internal sealed class EverythingSettingsFile
{
    private static readonly char[] LineBreaks = ['\r', '\n'];

    private readonly string[] _lines;

    private EverythingSettingsFile(string text, DateTime writtenAt)
    {
        _lines = text.Split(LineBreaks, StringSplitOptions.RemoveEmptyEntries);
        WrittenAt = writtenAt;
    }

    /// <summary>In UTC.</summary>
    public DateTime WrittenAt { get; }

    public bool Exists => WrittenAt > DateTime.MinValue;

    public static EverythingSettingsFile Read(string? path)
    {
        try
        {
            using var stream = new FileStream(path ?? throw new FileNotFoundException(), FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return new EverythingSettingsFile(reader.ReadToEnd(), File.GetLastWriteTimeUtc(path));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new EverythingSettingsFile(string.Empty, DateTime.MinValue);
        }
    }

    public string ValueOf(string name)
    {
        var start = name + "=";
        return Array.Find(_lines, line => line.StartsWith(start, StringComparison.OrdinalIgnoreCase))?.Substring(start.Length) ?? string.Empty;
    }
}
