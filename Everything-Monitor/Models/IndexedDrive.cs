namespace EverythingMonitor.Models;

/// <param name="IsOnline">Nothing if Everything doesn't know, for example for a file list.</param>
internal sealed record IndexedDrive(string Path, string Label, string IndexType, bool? IsOnline, DateTime? IndexedAt, IndexCounts Counts, long Size, long Memory);
