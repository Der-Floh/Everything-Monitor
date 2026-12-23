using EverythingMonitor.Models;
using EverythingMonitor.Utils;

namespace EverythingMonitor.Services;

/// <summary>How long names are on average, taken from a sample because reading all of them would take too long.</summary>
internal sealed class NameLengths
{
    private const int EnoughSamples = 50;

    private readonly Dictionary<string, Tally> _byFolder = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Tally> _byExtension = new(StringComparer.OrdinalIgnoreCase);
    private readonly Tally _all;

    public NameLengths(IEnumerable<ItemSample> samples)
    {
        foreach (var sample in samples)
        {
            _all = _all.Add(sample.NameBytes);
            if (FolderPath.ParentOf(sample.Path) is { } parent)
            {
                foreach (var folder in FolderPath.SelfAndParentsOf(parent))
                    Add(_byFolder, folder, sample.NameBytes);
            }

            if (!sample.IsFolder)
                Add(_byExtension, ExtensionOf(sample.Path), sample.NameBytes);
        }
    }

    public double Average => _all.Average;

    public double AverageIn(string folder) =>
        FolderPath.SelfAndParentsOf(folder).Select(path => _byFolder.TryGetValue(path, out var tally) ? tally : default).FirstOrDefault(HasEnoughSamples) is { Count: > 0 } found ? found.Average : Average;

    public double AverageOf(string extension) => _byExtension.TryGetValue(extension, out var tally) && HasEnoughSamples(tally) ? tally.Average : Average;

    public IEnumerable<string> MostCommonExtensions(int count) => _byExtension.OrderByDescending(entry => entry.Value.Count).Take(count).Select(entry => entry.Key);

    private static bool HasEnoughSamples(Tally tally) => tally.Count >= EnoughSamples;

    private static void Add(Dictionary<string, Tally> tallies, string key, int bytes)
    {
        tallies.TryGetValue(key, out var tally);
        tallies[key] = tally.Add(bytes);
    }

    private static string ExtensionOf(string path)
    {
        var name = FolderPath.NameOf(path);
        return name.Substring(name.LastIndexOf('.') is var dot and >= 0 ? dot + 1 : name.Length);
    }

    private readonly record struct Tally(int Count, long Bytes)
    {
        public double Average => Count > 0 ? (double)Bytes / Count : 0;

        public Tally Add(int bytes) => new(Count + 1, Bytes + bytes);
    }
}
