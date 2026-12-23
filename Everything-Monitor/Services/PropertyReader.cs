using EverythingMonitor.Interop;

namespace EverythingMonitor.Services;

internal static class PropertyReader
{
    private const uint PropertyCount = 418;

    /// <summary>Everything calls these indexed as well, but works them out from others without storing them.</summary>
    private static readonly HashSet<PropertyId> DerivedProperties =
    [
        PropertyId.DateModifiedTime,
        PropertyId.DateCreatedTime,
        PropertyId.DateAccessedTime,
        PropertyId.DateModifiedDate,
        PropertyId.DateCreatedDate,
        PropertyId.DateAccessedDate,
        PropertyId.OpenedBy,
    ];

    public static IReadOnlyList<StoredProperty> Read(EverythingSession session)
    {
        List<StoredProperty> properties = [];
        for (var id = PropertyId.Name; (uint)id < PropertyCount; id++)
        {
            if (!session.IsIndexed(id) || DerivedProperties.Contains(id))
                continue;

            var hasData = id is PropertyId.Name or PropertyId.Path || session.TypeOf(id) is PropertyType.Metadata or PropertyType.File or PropertyType.Content or PropertyType.Volume or PropertyType.PropertySystem;
            var hasFastSort = (hasData || id == PropertyId.Extension) && session.HasFastSort(id);
            if (hasData || hasFastSort)
                properties.Add(new StoredProperty(id, session.NameOf(id), hasData, hasFastSort));
        }

        return properties;
    }
}
