namespace EverythingMonitor.Models;

/// <param name="IsEnabled">Everything ignores the whole list if it's turned off in its options.</param>
/// <param name="IsKnown">Whether the entries could be read. If not, the list mustn't be replaced, because that could lose some.</param>
internal sealed record ExcludeListState(IReadOnlyList<string> Entries, bool IsEnabled, bool IsKnown);
