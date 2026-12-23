namespace EverythingMonitor.Models;

/// <summary>An exclude list that Everything already uses but hasn't written to its settings file yet.</summary>
/// <param name="SentAt">In UTC, like the times it's compared with.</param>
internal sealed record UnsavedExcludeList(string InstanceName, DateTime SentAt, IReadOnlyList<string> Entries);
