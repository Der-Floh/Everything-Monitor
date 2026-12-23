using EverythingMonitor.Interop;
using EverythingMonitor.Models;

namespace EverythingMonitor.Services;

/// <summary>Reads evenly spread items to find out how much Everything stores for an item on average.</summary>
internal sealed class IndexSampler(IReadOnlyList<StoredProperty> properties)
{
    private const int BatchCount = 200;
    private const int BatchSize = 100;
    private const int BytesPerFastSort = 8;
    private const int BytesPerStandardProperty = 8;
    private const int EndOfText = 1;

    private readonly StoredProperty[] _otherProperties = [.. properties.Where(property => property is { HasData: true, IsAlwaysStored: false, HasFixedSize: false })];
    private readonly Dictionary<PropertyId, long> _sampledBytes = [];
    private readonly List<ItemSample> _samples = [];

    public IndexCost Read(EverythingSession session, IndexCounts counts)
    {
        var request = new SearchRequest(string.Empty, [PropertyId.FullPath, PropertyId.NameBytes, .. _otherProperties.Select(property => property.Id)])
        {
            SortAscendingBy = PropertyId.Path,
            FormattedProperties = [.. _otherProperties.Select(property => property.Id)],
        };

        if (counts.Items <= BatchCount * BatchSize)
            session.Search(request, ReadSamples);
        else
        {
            for (var batch = 0; batch < BatchCount; batch++)
                session.Search(request with { FirstResult = counts.Items / BatchCount * batch, ResultCount = BatchSize }, ReadSamples);
        }

        var names = new NameLengths(_samples);
        return new IndexCost(counts, names, [.. properties.Select(property => UsageOf(property, counts, names)).OrderByDescending(usage => usage.TotalBytes)]);
    }

    private bool ReadSamples(SearchResults results)
    {
        for (var i = 0; i < results.Count; i++)
        {
            _samples.Add(new ItemSample(results.Text(i, PropertyId.FullPath), (int)results.CountOf(i, PropertyId.NameBytes), results.IsFolder(i)));
            foreach (var property in _otherProperties)
            {
                _sampledBytes.TryGetValue(property.Id, out var bytes);
                _sampledBytes[property.Id] = bytes + BytesOf(results, i, property.Id);
            }
        }

        return true;
    }

    private static int BytesOf(SearchResults results, int index, PropertyId property)
    {
        if (results.FormattedText(index, property).Length == 0)
            return 0;

        return results.ValueTypeOf(property) switch
        {
            PropertyValueType.Byte or PropertyValueType.ByteWithText => 1,
            PropertyValueType.Word or PropertyValueType.WordWithText => 2,
            PropertyValueType.DWord or PropertyValueType.DWordWithText or PropertyValueType.DWordFixedQ1K or PropertyValueType.Int32FixedQ1K or PropertyValueType.Int32FixedQ1M => 4,
            PropertyValueType.UInt64 or PropertyValueType.Dimensions or PropertyValueType.Count => 8,
            PropertyValueType.UInt128 => 16,
            _ => results.TextBytes(index, property) + EndOfText,
        };
    }

    private PropertyUsage UsageOf(StoredProperty property, IndexCounts counts, NameLengths names)
    {
        var dataBytes = property switch
        {
            { HasData: false } => 0,
            { Id: PropertyId.Name } => (long)(counts.Items * (names.Average + EndOfText)),
            { HasFixedSize: true } => counts.Items * BytesPerStandardProperty,
            _ => _samples.Count > 0 ? counts.Items * _sampledBytes[property.Id] / _samples.Count : 0,
        };
        var sortedItems = property.Id == PropertyId.Extension ? counts.Files : counts.Items;
        return new PropertyUsage(property.Name, dataBytes, property.HasFastSort ? sortedItems * BytesPerFastSort : 0, !property.IsAlwaysStored);
    }
}
