using System.Text;

using EverythingMonitor.Interop;

namespace EverythingMonitor.Services;

/// <summary>What a search has found. Only valid while <see cref="EverythingSession.Search"/> hands it out.</summary>
internal sealed class SearchResults(ResultListHandle results, IReadOnlyList<PropertyId> requested, byte[] buffer)
{
    public long FolderCount => (long)Everything3.GetFolderCount(results);

    public long FileCount => (long)Everything3.GetFileCount(results);

    public long TotalSize => ToSize(Everything3.GetTotalSize(results));

    public int Count => (int)Everything3.GetViewportCount(results);

    public PropertyValueType ValueTypeOf(PropertyId property) => Everything3.GetRequestValueType(results, (nuint)requested.TakeWhile(id => id != property).Count());

    public bool IsFolder(int index) => Everything3.IsFolder(results, (nuint)index);

    public string Text(int index, PropertyId property) => Encoding.UTF8.GetString(buffer, 0, TextBytes(index, property));

    /// <summary>The length of a text the way Everything stores it, which is UTF-8.</summary>
    public int TextBytes(int index, PropertyId property) => (int)Everything3.GetText(results, (nuint)index, property, buffer, (nuint)buffer.Length);

    public string FormattedText(int index, PropertyId property) =>
        Encoding.UTF8.GetString(buffer, 0, (int)Everything3.GetFormattedText(results, (nuint)index, property, buffer, (nuint)buffer.Length));

    public long CountOf(int index, PropertyId property) => (long)Everything3.GetCount(results, (nuint)index, property);

    public byte ByteOf(int index, PropertyId property) => Everything3.GetByte(results, (nuint)index, property);

    public long SizeOf(int index) => ToSize(Everything3.GetUInt64(results, (nuint)index, PropertyId.Size));

    public DateTime? DateOf(int index, PropertyId property) => Everything3.GetUInt64(results, (nuint)index, property) is var date and > 0 and < ulong.MaxValue ? DateTime.FromFileTime((long)date) : null;

    private static long ToSize(ulong size) => size == ulong.MaxValue ? 0 : (long)size;
}
