using EverythingMonitor.Interop;

namespace EverythingMonitor.Services;

internal sealed record SearchRequest(string Text, params PropertyId[] Properties)
{
    public const int AllResults = int.MaxValue;

    public IReadOnlyList<PropertyId> FormattedProperties { get; init; } = [];

    public PropertyId? SortDescendingBy { get; init; }

    public PropertyId? SortAscendingBy { get; init; }

    public long FirstResult { get; init; }

    public int ResultCount { get; init; } = AllResults;

    public bool WithTotalSize { get; init; }
}
