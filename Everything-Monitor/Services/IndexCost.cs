using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

internal sealed class IndexCost(IndexCounts counts, NameLengths names, IReadOnlyList<PropertyUsage> properties)
{
    private readonly double _bytesPerItemWithoutName = counts.Items > 0 ? (double)properties.Sum(property => property.TotalBytes) / counts.Items - names.Average : 0;

    public IReadOnlyList<PropertyUsage> Properties { get; } = properties;

    public long TotalBytes { get; } = properties.Sum(property => property.TotalBytes);

    public NameLengths Names { get; } = names;

    public long OfFolder(string path, long items) => (long)(items * (_bytesPerItemWithoutName + Names.AverageIn(path)));

    public long OfFileType(string extension, long files) => (long)(files * (_bytesPerItemWithoutName + Names.AverageOf(extension)));
}
