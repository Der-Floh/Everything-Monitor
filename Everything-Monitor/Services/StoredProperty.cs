using EverythingMonitor.Interop;

namespace EverythingMonitor.Services;

/// <param name="HasData">Everything can also have only a fast sort for a property that it takes from the name.</param>
internal sealed record StoredProperty(PropertyId Id, string Name, bool HasData, bool HasFastSort)
{
    public bool IsAlwaysStored => Id is PropertyId.Name or PropertyId.Path;

    /// <summary>Whether it takes the same space for every file and folder.</summary>
    public bool HasFixedSize => Id is PropertyId.Path or PropertyId.Size or PropertyId.DateModified or PropertyId.DateCreated or PropertyId.DateAccessed or PropertyId.Attributes;
}
